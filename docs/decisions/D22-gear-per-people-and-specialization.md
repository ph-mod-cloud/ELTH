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

## Clothing and armor (owner update, 2026-12-08, approved)
- Owner (verbatim): "الملابس خلها لكل عرق ولكل تخصص لبس معين يشتريه ويلبسه ولو حاول احد ثاني من عرق اخر او تخصص مختلف يلبسه ما يقبل الا لو كان نمط معين يعني تخصص حربي شعب سيرافيل او تخصص سحري سيرافيل او تخصص ترويض شعب سيرافيل"
- Each people and each specialization has its own clothing, which the player buys and wears.
- Someone of another people or another specialization cannot wear it: the game refuses.
- Exception, a **style** item: made for one people and one style (combat, magic or taming), for example "Serafel combat style". Any specialization of that people with that style can wear it.

- Owner (verbatim): "ممتاز برضو الملابس تطون بالقاعده ذي والجزمه والخوذه والقفازات كلها على كل الشعوب ماعدى الزينه والاكسسوارات تنفتح للجميع هذا شيء"
- The rule covers body clothing, boots, helmets and gloves, for every people.
- Cosmetics (costumes, wings and other decoration) and accessories are open to everyone.

## Starting gear (owner update, 2026-12-08, approved)
- Owner (verbatim): "طبعا الشخصيات تبدا بدون اسلحه ولا دروع ومع التطور والسقوط من الوحوش تطيح دروب وكذا"
- Characters start with no weapon and no armor. Gear comes with progress: monster drops (and buying, above).
- Owner (verbatim): "يكون لبس بدايه فقط يزيد كل حاجه تخدم الشعب +٤ وخلصنا"
- A new character wears a starter outfit of its people (simple clothes, not armor). It gives +4 to each stat that serves its people.
- [PROPOSAL] Which stats serve each people is set when people abilities are decided (D20); every people gets the same number of +4 stats so all stay equal in total power.

## Details [PROPOSAL – needs owner approval]
- Which style (combat, magic or taming) each specialization belongs to is set per specialization in data.
- A sub-specialization and its Sovereign can also wear the gear of the specialization they come from.
- Trainee (Level 1 to 9) has its own starter gear per people.
- The item tooltip shows the people and the specialization by name.

## Data
- Already supported: `ItemDef.raceRestrictions` and `ItemDef.classRestrictions` in `data/items/`. The equip check is built with the equipment system (not yet in the backlog of the vertical slice).
