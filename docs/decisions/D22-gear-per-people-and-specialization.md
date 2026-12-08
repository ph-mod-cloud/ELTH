# D22: Gear made for one people and one specialization

- Date: 2026-12-08
- Owner (Arabic, verbatim): "ايه برضو ابغى لكل تخصص ولكل شعب ملابسه الخاصه يعني مكتوب مخصصخ للشعب هذا وللتخصص هذا فهمت؟"
- Status: APPROVED (rule). Details below marked PROPOSAL need owner confirmation.

## Rule (approved)
- Every people (D20) and every specialization has its own gear.
- Each such item states on it which people and which specialization it is made for, and only that people and specialization can wear it.

## Weapons (owner update, 2026-12-08, approved)
- Owner (verbatim): "الاسلحه لا خلها مشتركه يعني ممكن اي شعب يلبس اي سلاح بس مثلا السفاح في امل الشعوب يستخدم سيفين عند لفل معين و لفل جي بي معين تفتح المهاره ويصير يستخدم سيفين اما الباقي لا يبقى يقدر يلبس بس سيف  او سيف ودرع وكذا فهمتني؟"
- Weapons are shared: any people can use any weapon.
- How a weapon is held depends on the specialization. Example: the assassin specialization unlocks dual wielding (two swords) through a skill at a set Level and JP; other specializations keep one sword, or sword and shield, and so on.
- The exact Level and JP of each such unlock are decided later.

## Details [PROPOSAL – needs owner approval]
- The people-and-specialization rule applies to armor. Accessories, costumes and wings stay shared by everyone.
- A sub-specialization and its Sovereign can also wear the gear of the specialization they come from.
- Trainee (Level 1 to 9) has its own starter gear per people.
- The item tooltip shows the people and the specialization by name.

## Data
- Already supported: `ItemDef.raceRestrictions` and `ItemDef.classRestrictions` in `data/items/`. The equip check is built with the equipment system (not yet in the backlog of the vertical slice).
