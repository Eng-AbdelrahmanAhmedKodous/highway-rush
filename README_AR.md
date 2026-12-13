# Highway Rush — لعبة 2D على Unity

لعبة عربيات على طريق سريع، ماشية بنفس فكرة Flappy Bird: تتفادى العربيات، وكل عربية تعديها بتاخد نقطة، ولو خبطت اللعبة بتخلص.

## اللعبة ومتطلبات الدكتورة

| المطلوب | اتعمل إزاي |
|---|---|
| 1. Score بيزيد لما أكسب | كل عربية تعديها بـ +1، والعملة بـ +5. وفيه Best Score بيتحفظ على الجهاز |
| 2. شاشة Restart / Quit لما أخسر | شاشة Game Over فيها Play Again و Main Menu و Quit (وزرار Enter بيعيد اللعب) |
| 3. Audio | موسيقى خلفية، صوت موتور بيعلى مع السرعة، صوت خبطة، صوت نقطة، صوت عملة، كليك للزراير |
| 4. Multiplayer أو Single | الاتنين: 1 Player و 2 Players على نفس الكيبورد |

**إضافات:** السرعة بتزيد مع الوقت، وفيه تريلات، وعدّاد km/h، وشاشة Pause، وانفجار وهزة للكاميرا لما تخبط، وشجر وخطوط طريق متحركة. والسبونر بيضمن إن فيه دايمًا حارة فاضية تعدي منها.

## التشغيل (5 دقايق)

1. اعمل clone للـ repo: `git clone https://github.com/Eng-AbdelrahmanAhmedKodous/highway-rush.git`
2. افتح Unity Hub، ودوس Add ثم Add project from disk، واختار الفولدر.
3. افتحه بـ **Unity 6000.7** (أي نسخة Unity 6 تانية غالبًا هتشتغل، و Unity هيعرض يعمل upgrade).
4. افتح `Assets/Scenes/SampleScene` ودوس **Play**.

لو عاوز السكريبتات بس: اعمل New Project بقالب **2D** وانسخ فولدر `Assets/Scripts` جوه فولدر `Assets` بتاعه.

خلاص كده. **مش محتاجين تضيفوا ولا GameObject ولا صورة ولا صوت**، لأن السكربت `GameBootstrap` بيبني اللعبة كلها لوحده أول ما تدوسوا Play.

## التحكم

| | Single Player | 2 Players |
|---|---|---|
| يمين / شمال | A / D أو الأسهم | لاعب 1: A / D — لاعب 2: الأسهم |
| Pause | Esc أو P | Esc أو P |
| كتم الصوت | M | M |
| بدء / إعادة اللعب | Enter | Enter |

في الـ 2 Players: اللي يخبط عربيته بتقف، والتاني بيكمل ويفضل يجمع نقط. لما الاتنين يخبطوا، اللعبة بتعلن مين كسب.

## الملفات ومين يشرح إيه (تقسيم لتيم من 4)

| الشخص | الملفات | بتعمل إيه |
|---|---|---|
| 1 | `PlayerCar.cs` و `InputHelper.cs` | حركة اللاعب بين الحارات والكيبورد |
| 2 | `TrafficCar.cs` و `TrafficSpawner.cs` و `Coin.cs` | العربيات والعملات وظهورها ومنع الحارات المقفولة |
| 3 | `GameManager.cs` و `UIManager.cs` | حالة اللعبة والسكور والتصادم والشاشات (Menu / Pause / Game Over) |
| 4 | `AudioManager.cs` و `SoundFactory.cs` و `RoadScroller.cs` و `SpriteFactory.cs` و `Effects.cs` | الصوت والرسومات والطريق والانفجار |

`GameBootstrap.cs` هو نقطة البداية، وبيوصّل كل ده ببعض.

## لو الدكتورة طلبت تعديل (أشهر التعديلات)

كل الأرقام دي في أول `GameManager.cs`:

| عايزين | غيّروا |
|---|---|
| حارات أكتر أو أقل | `LaneCount` |
| اللعبة أسرع أو أبطأ | `StartSpeed` و `MaxSpeed` |
| الصعوبة تزيد أسرع | `Acceleration` |
| العملة بكام | `CoinValue` |
| لون عربية اللاعب | `P1Color` و `P2Color` |
| العربيات تكتر أو تقل | في `TrafficSpawner.cs` غيّروا الأرقام `1.05f, 0.4f` (المسافة بين كل عربية والتانية) |
| تريلات أكتر | في `TrafficSpawner.cs` غيّروا `0.2f` في `Random.value < 0.2f` |

## أصوات أو صور حقيقية (اختياري)

- **أصوات:** اعملوا GameObject فاضي في الـ Scene، وضيفوا عليه `GameBootstrap`، واسحبوا ملفات الصوت (mp3 أو wav) في الخانات اللي في الـ Inspector. أي خانة تفضل فاضية اللعبة هتستخدم الصوت المتولد بتاعها.
- **صور:** بدّلوا `SpriteFactory.Car(...)` بـ Sprite بتاعكم جوه `PlayerCar.Create` و `TrafficCar.Create`.

## Build (ملف exe)

افتحوا File ثم Build Settings، واختاروا Windows، واضغطوا Build.

## لو حصلت مشكلة

- **إيرور فيه كلمة `Input` أو `InputSystem`:** روحوا Edit ثم Project Settings ثم Player ثم Active Input Handling، واختاروا **Both**.
- **العربيات سودا أو مش باينة:** استخدموا الـ SampleScene اللي جاية مع القالب (فيها Global Light 2D).
- **النص بتاع الشاشات بالإنجليزي:** ده مقصود، لأن الـ Text العادي في Unity مبيكتبش عربي صح.
