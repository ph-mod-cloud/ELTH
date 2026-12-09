using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Elth.Shared.Formulas;
using Elth.Shared.Net;
using Godot;
using LiteNetLib;

namespace ElthClient;

/// <summary>
/// Tasks 25 and 26: login screen, zone connection, input, prediction and rendering.
/// No game rules here: movement comes from <see cref="Movement"/> and <see cref="ClientPrediction"/> in Elth.Shared,
/// and the server decides every position. The client sends intent (move direction) only.
///
/// Task 29: click a monster to target it, double-click to auto-attack (basic skill once a second, walking closer
/// when far), keys 1-3 use hotbar skills on the target, "+" spends a Skill Point. Damage, HP and progression all come
/// from server messages.
///
/// Dev command line (after "--"): --auth URL --zone HOST:PORT --email E --password P --register --autologin
///   --bot (walks in a circle, for testing) --screenshot FILE --screenshot-after SECONDS --quit-after SECONDS
/// </summary>
public partial class Main : Node3D
{
    private const string ZoneKey = "elth"; // must match ZoneServer.ConnectionKey

    private static readonly System.Net.Http.HttpClient Http = new() { Timeout = System.TimeSpan.FromSeconds(10) };

    private readonly Dictionary<string, string> _args = new();
    private readonly Dictionary<uint, Avatar> _avatars = new();
    private readonly ClientPrediction _prediction = new();

    private NetManager? _net;
    private NetPeer? _peer;
    private string _token = "";
    private uint _myEntityId;
    private bool _inZone;
    private double _tickAccumulator;
    private double _clock;
    private Vector3 _renderError;      // visual-only offset after a correction, decays to zero
    private Vector2 _prevPredicted, _currPredicted;

    // Task 29: combat UI state. Values shown here always come from the server.
    private const float PickRadiusPixels = 40f;
    private const float AutoAttackApproach = (float)Elth.Shared.Definitions.SkillDef.MeleeRange - 0.5f;   // walk next to the target; slot 0 is a melee skill
    private const double AutoAttackInterval = 1.0;    // the server's global cooldown is 1 s
    private uint _targetId;
    private bool _autoAttack;
    private double _nextAutoAttack;
    private int? _queuedSkill;   // a number key pressed with a target: cast it at the next chance, then keep auto-attacking
    private readonly Dictionary<uint, (string Name, int Level)> _monsterInfo = [];
    private RichTextLabel _targetFrame = null!;
    private uint _intentSeq;
    private ProgressUpdate _progress = new(1, 0, 0, 0);
    private readonly List<(string Id, int Rank)> _skills = new();
    private string _lastMessage = "";
    private HBoxContainer _hotbar = null!;

    private LineEdit _authUrl = null!, _zoneAddr = null!, _email = null!, _password = null!;
    private Label _status = null!, _hud = null!;
    private Control _loginPanel = null!;
    private Camera3D _camera = null!;
    // Right mouse drag orbits the camera around the player; defaults give the old fixed (0, 9, 9) offset.
    private float _camYaw, _camPitch = Mathf.Pi / 4;
    // Left click on the ground walks there; keys, a monster click or arriving clear it.
    private Vector2? _moveTarget;
    private const float CamDistance = 12.7279f;   // length of (0, 9, 9)

    private sealed class Avatar(Node3D node, bool local, EntityKind kind, Label3D label, Node3D hpFill)
    {
        public Node3D Node { get; } = node;
        public bool Local { get; } = local;
        public EntityKind Kind { get; } = kind;
        public Label3D Label { get; } = label;
        public Node3D HpFill { get; } = hpFill;
        public Vector3 Target;
        public int Hp, MaxHp;
    }

    public override void _Ready()
    {
        ParseArgs();
        BuildWorld();
        BuildLoginUi();
        if (_args.ContainsKey("autologin")) _ = LoginAsync(_args.ContainsKey("register"));
    }

    private void ParseArgs()
    {
        var a = OS.GetCmdlineUserArgs();
        for (var i = 0; i < a.Length; i++)
        {
            if (!a[i].StartsWith("--")) continue;
            var key = a[i][2..];
            var hasValue = i + 1 < a.Length && !a[i + 1].StartsWith("--");
            _args[key] = hasValue ? a[++i] : "true";
        }
    }

    private string Arg(string key, string fallback) => _args.TryGetValue(key, out var v) ? v : fallback;

    // ---------- scene ----------

    private void BuildWorld()
    {
        var env = new WorldEnvironment
        {
            Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.Color,
                BackgroundColor = new Color(0.13f, 0.12f, 0.16f),
                AmbientLightSource = Godot.Environment.AmbientSource.Color,
                AmbientLightColor = new Color(0.55f, 0.55f, 0.6f),
            },
        };
        AddChild(env);

        var sun = new DirectionalLight3D { ShadowEnabled = true };
        sun.RotationDegrees = new Vector3(-55, 35, 0);
        AddChild(sun);

        var ground = new MeshInstance3D
        {
            Mesh = new PlaneMesh { Size = new Vector2(200, 200), SubdivideWidth = 0, SubdivideDepth = 0 },
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoTexture = CheckerTexture(),
                Uv1Scale = new Vector3(100, 100, 1),
                TextureFilter = BaseMaterial3D.TextureFilterEnum.NearestWithMipmaps,
            },
        };
        AddChild(ground);

        _camera = new Camera3D { Position = new Vector3(0, 9, 9), Current = true };
        AddChild(_camera);
        _camera.LookAt(Vector3.Zero);
    }

    private static ImageTexture CheckerTexture()
    {
        var img = Image.CreateEmpty(2, 2, false, Image.Format.Rgb8);
        var a = new Color(0.32f, 0.28f, 0.26f);
        var b = new Color(0.27f, 0.24f, 0.22f);
        img.SetPixel(0, 0, a); img.SetPixel(1, 1, a);
        img.SetPixel(1, 0, b); img.SetPixel(0, 1, b);
        return ImageTexture.CreateFromImage(img);
    }

    private Avatar CreateAvatar(uint id, bool local, EntityKind kind)
    {
        var monster = kind == EntityKind.Monster;
        var root = new Node3D();
        var body = new MeshInstance3D
        {
            Mesh = new CapsuleMesh { Radius = 0.4f, Height = 1.8f },
            Position = new Vector3(0, 0.9f, 0),
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = local ? new Color(0.25f, 0.55f, 1f) : monster ? new Color(0.8f, 0.15f, 0.15f) : new Color(1f, 0.55f, 0.2f),
            },
        };
        var nose = new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = new Vector3(0.2f, 0.2f, 0.3f) },
            Position = new Vector3(0, 1.4f, 0.45f),
        };
        var label = new Label3D
        {
            Text = local ? "You" : monster ? (_monsterInfo.TryGetValue(id, out var info) ? info.Name : $"Monster {id}") : $"Player {id}",
            Position = new Vector3(0, 2.5f, 0),
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            FontSize = 48,
            OutlineSize = 8,
        };
        // HP bar: a red back quad and a green fill quad scaled by HP / MaxHp, both facing the camera.
        var bar = new Node3D { Position = new Vector3(0, 2.15f, 0) };
        bar.AddChild(BarQuad(new Color(0.35f, 0.05f, 0.05f), 0));
        var fill = new Node3D();
        fill.AddChild(BarQuad(new Color(0.2f, 0.85f, 0.25f), 0.001f));
        bar.AddChild(fill);
        root.AddChild(body);
        root.AddChild(nose);
        root.AddChild(label);
        root.AddChild(bar);
        AddChild(root);
        return new Avatar(root, local, kind, label, fill);
    }

    private static MeshInstance3D BarQuad(Color color, float zOffset) => new()
    {
        Mesh = new QuadMesh { Size = new Vector2(1.2f, 0.12f) },
        Position = new Vector3(0, 0, zOffset),
        MaterialOverride = new StandardMaterial3D
        {
            AlbedoColor = color,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled,
            BillboardKeepScale = true,   // without this the billboard drops the fill's HP scale
            NoDepthTest = true,
        },
    };

    private void BuildLoginUi()
    {
        var layer = new CanvasLayer();
        AddChild(layer);

        _hud = new Label { Position = new Vector2(12, 8) };
        layer.AddChild(_hud);

        // Target frame: name, level and HP of the selected monster, top center.
        _targetFrame = new RichTextLabel { BbcodeEnabled = true, FitContent = true, ScrollActive = false, MouseFilter = Control.MouseFilterEnum.Ignore, CustomMinimumSize = new Vector2(320, 0) };
        _targetFrame.AddThemeFontSizeOverride("normal_font_size", 20);
        _targetFrame.SetAnchorsPreset(Control.LayoutPreset.CenterTop);
        _targetFrame.Position += new Vector2(-160, 8);
        layer.AddChild(_targetFrame);

        _hotbar = new HBoxContainer();
        _hotbar.SetAnchorsPreset(Control.LayoutPreset.CenterBottom);
        _hotbar.Position += new Vector2(-200, -60);
        layer.AddChild(_hotbar);

        var center = new CenterContainer();
        center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        layer.AddChild(center);
        _loginPanel = center;

        var panel = new PanelContainer { CustomMinimumSize = new Vector2(360, 0) };
        center.AddChild(panel);
        var box = new VBoxContainer();
        box.AddThemeConstantOverride("separation", 8);
        var margin = new MarginContainer();
        foreach (var side in new[] { "left", "right", "top", "bottom" }) margin.AddThemeConstantOverride($"margin_{side}", 16);
        panel.AddChild(margin);
        margin.AddChild(box);

        box.AddChild(new Label { Text = "ELTH", HorizontalAlignment = HorizontalAlignment.Center });
        _authUrl = Field(box, "Auth service", Arg("auth", "http://localhost:5004"));
        _zoneAddr = Field(box, "Zone server", Arg("zone", "127.0.0.1:7777"));
        _email = Field(box, "Email", Arg("email", ""));
        _password = Field(box, "Password", Arg("password", ""));
        _password.Secret = true;

        var buttons = new HBoxContainer();
        var login = new Button { Text = "Log in", SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        var register = new Button { Text = "Register (dev)", SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        login.Pressed += () => _ = LoginAsync(register: false);
        register.Pressed += () => _ = LoginAsync(register: true);
        buttons.AddChild(login);
        buttons.AddChild(register);
        box.AddChild(buttons);

        _status = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        box.AddChild(_status);
    }

    private static LineEdit Field(VBoxContainer box, string label, string value)
    {
        box.AddChild(new Label { Text = label });
        var edit = new LineEdit { Text = value };
        box.AddChild(edit);
        return edit;
    }

    // ---------- login (task 25) ----------

    private sealed record LoginResponse(string Token, System.DateTime ExpiresAt);

    private async Task LoginAsync(bool register)
    {
        var url = _authUrl.Text.TrimEnd('/');
        var creds = new { email = _email.Text, password = _password.Text };
        try
        {
            if (register)
            {
                _status.Text = "Registering...";
                var r = await Http.PostAsJsonAsync($"{url}/register", creds);
                if (!r.IsSuccessStatusCode && r.StatusCode != System.Net.HttpStatusCode.Conflict)
                {
                    _status.Text = $"Register failed: {(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}";
                    return;
                }
            }
            _status.Text = "Logging in...";
            var res = await Http.PostAsJsonAsync($"{url}/login", creds);
            if (!res.IsSuccessStatusCode)
            {
                _status.Text = res.StatusCode == System.Net.HttpStatusCode.Unauthorized
                    ? "Wrong email or password."
                    : $"Login failed: {(int)res.StatusCode}";
                return;
            }
            var body = await res.Content.ReadFromJsonAsync<LoginResponse>();
            _token = body!.Token;
            ConnectZone();
        }
        catch (System.Exception e)
        {
            _status.Text = $"Cannot reach the auth service: {e.Message}";
        }
    }

    // ---------- zone (task 26) ----------

    private void ConnectZone()
    {
        var parts = _zoneAddr.Text.Split(':');
        var host = parts[0];
        var port = parts.Length > 1 ? int.Parse(parts[1]) : 7777;

        var listener = new EventBasedNetListener();
        listener.PeerConnectedEvent += peer =>
        {
            _peer = peer;
            Send(new Handshake(Protocol.Version, _token), DeliveryMethod.ReliableOrdered);
            _status.Text = "Connected, joining zone...";
        };
        listener.NetworkReceiveEvent += (_, reader, _, _) =>
        {
            var bytes = reader.GetRemainingBytes();
            reader.Recycle();
            OnServerMessage(Protocol.ReadServer(bytes));
        };
        listener.PeerDisconnectedEvent += (_, info) =>
        {
            var reason = info.Reason.ToString();
            if (info.AdditionalData.AvailableBytes > 0
                && Protocol.ReadServer(info.AdditionalData.GetRemainingBytes()) is HandshakeResult { Accepted: false } r)
                reason = r.Reason;
            LeaveZone($"Disconnected: {reason}");
        };

        _net = new NetManager(listener) { AutoRecycle = false };
        _net.Start();
        _net.Connect(host, port, ZoneKey);
        _status.Text = $"Connecting to {host}:{port}...";
    }

    private void LeaveZone(string message)
    {
        _inZone = false;
        _targetId = 0;
        _autoAttack = false;
        _skills.Clear();
        RebuildHotbar();
        _peer = null;
        foreach (var a in _avatars.Values) a.Node.QueueFree();
        _avatars.Clear();
        _loginPanel.Visible = true;
        _status.Text = message;
    }

    private void Send(IClientMessage m, DeliveryMethod method) => _peer?.Send(Protocol.Write(m), method);

    private void OnServerMessage(IServerMessage msg)
    {
        switch (msg)
        {
            case HandshakeResult { Accepted: true } r:
                _myEntityId = r.PlayerEntityId;
                _inZone = true;
                _loginPanel.Visible = false;
                break;
            case EntitySnapshot s:
                ApplySnapshot(s);
                break;
            case DamageEvent d:
                if (_avatars.TryGetValue(d.TargetId, out var hit)) ShowDamage(hit, d.Amount, d.Crit);
                break;
            case SkillRejected r:
                _lastMessage = r.Reason;
                if (r.Reason == "invalid target") _autoAttack = false;
                break;
            case ProgressUpdate p:
                if (p.Level > _progress.Level && _progress.Level > 0 && _inZone) _lastMessage = $"Level up! Level {p.Level}";
                _progress = p;
                RebuildHotbar();
                break;
            case MonsterInfo info:
                _monsterInfo[info.EntityId] = (info.Name.Replace("PLACEHOLDER_", ""), info.Level);
                if (_avatars.TryGetValue(info.EntityId, out var named)) named.Label.Text = _monsterInfo[info.EntityId].Name;
                break;
            case SkillRankUpdate u:
                var i = _skills.FindIndex(k => k.Id == u.SkillId);
                if (i >= 0) _skills[i] = (u.SkillId, u.SkillLevel); else _skills.Add((u.SkillId, u.SkillLevel));
                RebuildHotbar();
                break;
        }
    }

    private void ApplySnapshot(EntitySnapshot s)
    {
        var seen = new HashSet<uint>();
        foreach (var e in s.Entities)
        {
            seen.Add(e.Id);
            var local = e.Id == _myEntityId;
            if (!_avatars.TryGetValue(e.Id, out var avatar))
            {
                avatar = _avatars[e.Id] = CreateAvatar(e.Id, local, e.Kind);
                avatar.Node.Position = new Vector3(e.X, e.Y, e.Z);
                if (local) _prevPredicted = _currPredicted = new Vector2(e.X, e.Z);
            }
            avatar.Node.Rotation = new Vector3(0, Mathf.DegToRad(e.Yaw), 0);
            avatar.Hp = e.Hp;
            avatar.MaxHp = e.MaxHp;
            avatar.HpFill.Scale = new Vector3(e.MaxHp > 0 ? Mathf.Max(0.001f, (float)e.Hp / e.MaxHp) : 0, 1, 1);
            avatar.Label.Modulate = e.Id == _targetId ? new Color(0.3f, 0.6f, 1f) : Colors.White;   // selected target: blue name

            if (local)
            {
                var before = new Vector2(_prediction.X, _prediction.Z);
                _prediction.Reconcile(e.X, e.Z, s.LastProcessedInputSeq);
                var after = new Vector2(_prediction.X, _prediction.Z);
                _renderError += new Vector3(before.X - after.X, 0, before.Y - after.Y);
                _prevPredicted += after - before;
                _currPredicted = after;
            }
            else
            {
                avatar.Target = new Vector3(e.X, e.Y, e.Z);
            }
        }
        foreach (var id in new List<uint>(_avatars.Keys))
        {
            if (seen.Contains(id)) continue;
            _avatars[id].Node.QueueFree();   // left our area of interest
            _avatars.Remove(id);
            if (id == _targetId) { _targetId = 0; _autoAttack = false; }   // died or out of view
        }
    }

    private Vector2 ReadDirection()
    {
        if (_args.ContainsKey("bot"))
        {
            var phase = (float)_clock * 0.8f + _myEntityId * 2f;
            return new Vector2(Mathf.Cos(phase), Mathf.Sin(phase));
        }
        if (_email.HasFocus() || _password.HasFocus()) return Vector2.Zero;
        var d = Vector2.Zero;
        if (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Up)) d.Y -= 1;
        if (Input.IsKeyPressed(Key.S) || Input.IsKeyPressed(Key.Down)) d.Y += 1;
        if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left)) d.X -= 1;
        if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right)) d.X += 1;
        if (d.LengthSquared() > 1) d = d.Normalized();
        // Keys move relative to the camera: W is away from the camera, D is the camera's right.
        var (sin, cos) = (Mathf.Sin(_camYaw), Mathf.Cos(_camYaw));
        return new Vector2(d.X * cos + d.Y * sin, -d.X * sin + d.Y * cos);
    }

    public override void _Process(double delta)
    {
        _clock += delta;
        _net?.PollEvents();

        if (_inZone)
        {
            _tickAccumulator += delta;
            while (_tickAccumulator >= Movement.TickSeconds)
            {
                _tickAccumulator -= Movement.TickSeconds;
                var dir = ReadDirection();
                if (dir != Vector2.Zero || (_avatars.TryGetValue(_myEntityId, out var self) && self.Hp <= 0))
                {
                    _autoAttack = false;   // moving by hand or dying cancels auto-attack
                    _moveTarget = null;
                    _queuedSkill = null;
                }
                else if (_autoAttack) dir = AutoAttack();
                else if (_moveTarget is { } goal) dir = WalkTo(goal);
                _prevPredicted = new Vector2(_prediction.X, _prediction.Z);
                Send(_prediction.Apply(dir.X, dir.Y), DeliveryMethod.Sequenced);
                _currPredicted = new Vector2(_prediction.X, _prediction.Z);
            }
            RenderAvatars(delta);
        }

        _hud.Text = _inZone ? HudText() : "";
        _targetFrame.Text = _inZone ? TargetFrameText() : "";   // bbcode

        HandleDevAutomation();
    }

    private void RenderAvatars(double delta)
    {
        var alpha = (float)(_tickAccumulator / Movement.TickSeconds);
        _renderError *= Mathf.Exp(-10f * (float)delta);
        var smooth = 1f - Mathf.Exp(-15f * (float)delta);

        foreach (var (id, a) in _avatars)
        {
            if (a.Local)
            {
                var p = _prevPredicted.Lerp(_currPredicted, alpha);
                a.Node.Position = new Vector3(p.X, a.Node.Position.Y, p.Y) + _renderError;
                var flat = CamDistance * Mathf.Cos(_camPitch);
                _camera.Position = a.Node.Position + new Vector3(flat * Mathf.Sin(_camYaw), CamDistance * Mathf.Sin(_camPitch), flat * Mathf.Cos(_camYaw));
                _camera.LookAt(a.Node.Position);
            }
            else
            {
                a.Node.Position = a.Node.Position.Lerp(a.Target, smooth);
            }
        }
    }

    // ---------- dev automation ----------

    private bool _screenshotTaken;

    // ---------- combat UI (task 29) ----------

    public override void _UnhandledInput(InputEvent e)
    {
        if (!_inZone) return;
        if (e is InputEventMouseMotion motion && (motion.ButtonMask & MouseButtonMask.Right) != 0)
        {
            _camYaw -= motion.Relative.X * 0.005f;
            _camPitch = Mathf.Clamp(_camPitch + motion.Relative.Y * 0.005f, Mathf.DegToRad(10), Mathf.DegToRad(80));
        }
        else if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } click)
        {
            _targetId = PickMonster(click.Position);
            _autoAttack = _targetId != 0 && click.DoubleClick;
            _queuedSkill = null;
            _moveTarget = _targetId == 0 ? GroundPoint(click.Position) : null;
            _nextAutoAttack = 0;
        }
        else if (e is InputEventKey { Pressed: true, Echo: false } key && key.Keycode is >= Key.Key1 and <= Key.Key3)
        {
            var slot = (int)(key.Keycode - Key.Key1);
            if (_targetId != 0 && slot < _skills.Count)
            {
                (_queuedSkill, _autoAttack, _nextAutoAttack, _moveTarget) = (slot, true, 0, null);
            }
            else UseSkill(slot);
        }
    }

    /// <summary>Tab: target the next monster by distance (nearest first, then further out, then back to the nearest).
    /// Handled in _Input so the UI's focus navigation does not take the Tab key.</summary>
    public override void _Input(InputEvent e)
    {
        if (!_inZone || e is not InputEventKey { Pressed: true, Echo: false, Keycode: Key.Tab }) return;
        GetViewport().SetInputAsHandled();
        if (!_avatars.TryGetValue(_myEntityId, out var me)) return;
        var byDistance = _avatars.Where(kv => kv.Value.Kind == EntityKind.Monster && kv.Value.Hp > 0)
            .OrderBy(kv => kv.Value.Node.Position.DistanceTo(me.Node.Position)).Select(kv => kv.Key).ToList();
        if (byDistance.Count == 0) return;
        _targetId = byDistance[(byDistance.IndexOf(_targetId) + 1) % byDistance.Count];   // IndexOf is -1 with no target
        _autoAttack = false;
    }

    /// <summary>The monster drawn closest to the cursor, within a few pixels; 0 when none.</summary>
    private uint PickMonster(Vector2 mouse)
    {
        uint best = 0;
        var bestDistance = PickRadiusPixels;
        foreach (var (id, a) in _avatars)
        {
            var point = a.Node.Position + new Vector3(0, 0.9f, 0);
            if (a.Kind != EntityKind.Monster || _camera.IsPositionBehind(point)) continue;
            var d = _camera.UnprojectPosition(point).DistanceTo(mouse);
            if (d < bestDistance) (best, bestDistance) = (id, d);
        }
        return best;
    }

    private void UseSkill(int slot)
    {
        if (slot >= _skills.Count) return;
        if (_targetId == 0) { _lastMessage = "no target: click a monster"; return; }
        Send(new SkillIntent(++_intentSeq, _skills[slot].Id, _targetId), DeliveryMethod.ReliableOrdered);
    }

    /// <summary>Auto-attack: walk towards the target while far, otherwise use the first hotbar skill once a second.</summary>
    /// <summary>Where the cursor ray meets the ground plane under the player; null when it points at the sky.</summary>
    private Vector2? GroundPoint(Vector2 mouse)
    {
        var y = _avatars.TryGetValue(_myEntityId, out var me) ? me.Node.Position.Y : 0f;
        var origin = _camera.ProjectRayOrigin(mouse);
        var ray = _camera.ProjectRayNormal(mouse);
        if (ray.Y >= -0.001f) return null;
        var hit = origin + ray * ((y - origin.Y) / ray.Y);
        return new Vector2(hit.X, hit.Z);
    }

    private Vector2 WalkTo(Vector2 goal)
    {
        var offset = goal - new Vector2(_prediction.X, _prediction.Z);
        if (offset.Length() > 0.3f) return offset.Normalized();
        _moveTarget = null;
        return Vector2.Zero;
    }

    private Vector2 AutoAttack()
    {
        if (!_avatars.TryGetValue(_targetId, out var target) || !_avatars.TryGetValue(_myEntityId, out var me))
        {
            _autoAttack = false;
            return Vector2.Zero;
        }
        var offset = new Vector2(target.Node.Position.X - me.Node.Position.X, target.Node.Position.Z - me.Node.Position.Z);
        if (offset.Length() > AutoAttackApproach) return offset.Normalized();
        if (_clock >= _nextAutoAttack)
        {
            _nextAutoAttack = _clock + AutoAttackInterval;
            UseSkill(_queuedSkill ?? 0);
            _queuedSkill = null;
        }
        return Vector2.Zero;
    }

    private void RebuildHotbar()
    {
        foreach (var child in _hotbar.GetChildren()) child.QueueFree();
        for (var i = 0; i < _skills.Count && i < 3; i++)
        {
            var slot = i;
            var (id, rank) = _skills[i];
            var use = new Button { Text = $"[{i + 1}] {ShortName(id)}  r{rank}", CustomMinimumSize = new Vector2(150, 40) };
            use.Pressed += () => UseSkill(slot);
            _hotbar.AddChild(use);
            var raise = new Button { Text = "+", Disabled = _progress.UnspentSkillPoints == 0, TooltipText = "Spend a Skill Point" };
            raise.Pressed += () => Send(new SpendSkillPoint(++_intentSeq, id), DeliveryMethod.ReliableOrdered);
            _hotbar.AddChild(raise);
        }
    }

    private static string ShortName(string skillId) => skillId[(skillId.LastIndexOf('_') + 1)..];

    private void ShowDamage(Avatar target, int amount, bool crit)
    {
        var text = new Label3D
        {
            Text = crit ? $"{amount}!" : amount.ToString(),
            Modulate = crit ? new Color(1, 0.85f, 0.1f) : target.Local ? new Color(1, 0.3f, 0.3f) : Colors.White,
            FontSize = crit ? 96 : 64,
            OutlineSize = 12,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            NoDepthTest = true,
            Position = target.Node.Position + new Vector3(0, 2.8f, 0),
        };
        AddChild(text);
        var tween = CreateTween();
        tween.TweenProperty(text, "position:y", text.Position.Y + 1.5f, 1.0);
        tween.Parallel().TweenProperty(text, "modulate:a", 0f, 1.0);
        tween.TweenCallback(Callable.From(text.QueueFree));
    }

    private string TargetFrameText()
    {
        if (!_avatars.TryGetValue(_targetId, out var t)) return "";
        var (name, level) = _monsterInfo.GetValueOrDefault(_targetId, ($"Monster {_targetId}", 0));
        var lv = Mathf.Abs(level - _progress.Level) >= 20 ? $"[color=red]Lv {level}[/color]" : $"Lv {level}";   // 20+ level gap: red
        return $"[center]{name}   {lv}\nHP {t.Hp} / {t.MaxHp}[/center]";
    }

    private string HudText()
    {
        var p = _progress;
        var xpNeeded = p.Level < Progression.LevelCap ? Progression.XpToNext(p.Level).ToString() : "max";
        var target = _avatars.TryGetValue(_targetId, out var t)
            ? $"Target: Monster {_targetId}  HP {t.Hp}/{t.MaxHp}{(_autoAttack ? "  (auto-attack)" : "")}"
            : "Target: none (click a monster, double-click to attack)";
        var sp = p.UnspentSkillPoints > 0 ? $"  Skill Points: {p.UnspentSkillPoints} unspent (press +)" : "  Skill Points: 0";
        var me = _avatars.TryGetValue(_myEntityId, out var a) ? $"  HP {a.Hp}/{a.MaxHp}" : "";
        return $"Level {p.Level}  XP {p.Xp}/{xpNeeded}  JP {p.Jp}{sp}{me}\n{target}\n{_lastMessage}\n" +
               $"WASD / arrows to move, 1-3 skills   ping {_peer?.Ping ?? 0} ms";
    }

    private void HandleDevAutomation()
    {
        if (!_screenshotTaken && _args.TryGetValue("screenshot", out var file)
            && _clock >= double.Parse(Arg("screenshot-after", "5"), System.Globalization.CultureInfo.InvariantCulture))
        {
            _screenshotTaken = true;
            GetViewport().GetTexture().GetImage().SavePng(file);
            GD.Print($"Screenshot saved: {file}");
        }
        if (_args.TryGetValue("quit-after", out var q)
            && _clock >= double.Parse(q, System.Globalization.CultureInfo.InvariantCulture))
            GetTree().Quit();
    }

    public override void _ExitTree()
    {
        _peer?.Disconnect();
        _net?.Stop();
    }
}
