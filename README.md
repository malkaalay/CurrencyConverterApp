<div dir="rtl">

# نظام تحويل العملات

تطبيق مكتبي بلغة C# وWindows Forms على ‎.NET Framework 4.6.1‎. يقرأ أسعار الصرف من ملفات JSON يومية، ويعمل دون إنترنت ودون قاعدة بيانات.

## التشغيل

1. افتح `CurrencyConverterApp.sln` في Visual Studio.
2. ضع ملفات الأسعار في مجلد `CurrencyConverterApp/Data`، وهي تُنسخ تلقائياً عند البناء.
3. اضغط F5، ثم ادخل باسم المستخدم `Admin` وكلمة المرور `123`.

## الأصناف

| الصنف | الوظيفة |
|---|---|
| `DailyRates` | أسعار يوم واحد، ويتحقق من صحتها عند الإنشاء |
| `RateRow` | صف في جدول الأسعار |
| `HistoryPoint` و`HistoryStatistics` | نقطة الرسم، وإحصاءات الفترة |
| `ImportResult` | عدد الملفات الناجحة ورسائل الملفات الفاشلة |
| `IRateReader` | واجهة برمجية لقارئ الأسعار |
| `RateFileReader` | صنف مجرد يقرأ الملف ويعالج الأخطاء |
| `JsonRateReader` | يرث الصنف السابق ويحلل JSON |
| `RateArchive` | أرشيف الأيام المرتب حسب التاريخ |
| `ICurrencyConverter` و`CurrencyConverter` | منطق التحويل |
| `FavoritesService` | الأزواج المفضلة المؤقتة |
| `HistoryService` | استخراج أسعار عملة خلال فترة |
| `LoginService` | التحقق من بيانات الدخول |
| `AppSession` | خدمات جلسة الاستخدام الواحدة |
| `PageForm` | الأب المشترك للشاشات الداخلية |
| `MainForm` | النافذة الرئيسية والتنقل بين الشاشات |

## مبادئ OOP

- **التغليف:** القاموس داخل `DailyRates` خاص، ولا يُقرأ إلا عبر دوال الصنف.
- **التجريد:** `RateFileReader` يحدد خطوات القراءة، ويترك `Parse` للصنف الوارث.
- **الوراثة:** `JsonRateReader` يرث `RateFileReader`، والشاشات الداخلية ترث `PageForm`.
- **تعدد الأشكال:** كل شاشة تعيد تعريف `PageTitle`، و`MainForm` تفتح أي شاشة بالدالة نفسها.
- **الواجهات البرمجية:** `RateArchive` يعتمد على `IRateReader` لا على قارئ محدد.

## تراكيب البيانات

| التركيب | الاستخدام | السبب |
|---|---|---|
| `Dictionary<string, decimal>` | أسعار اليوم | وصول مباشر إلى السعر برمز العملة |
| `SortedList<DateTime, DailyRates>` | الأرشيف | ترتيب تلقائي، والأحدث هو آخر عنصر |
| `List<Tuple<string, string>>` | المفضلة | زوج بسيط، والمقارنة بالقيمة تمنع التكرار |
| `List<RateRow>` و`List<HistoryPoint>` | الجدول والرسم | الربط بـ `DataGridView` والمرور على النقاط بالترتيب |

## قاعدة الحساب

الناتج = المبلغ × (سعر العملة الهدف ÷ سعر العملة المصدر)

## ملاحظات على السلوك

- الاستيراد يضيف الملفات إلى الذاكرة. لتبقى بعد إغلاق البرنامج ضعها في مجلد `Data`.
- استيراد يوم موجود مسبقاً يستبدل أسعاره.
- الأيام الناقصة لا تظهر كنقاط في الرسم البياني.

## حالات الاختبار

| # | الخطوات | النتيجة المتوقعة |
|---|---|---|
| 1 | الدخول بـ Admin / 123 | تفتح الشاشة الرئيسية |
| 2 | الدخول بكلمة مرور خاطئة | رسالة خطأ، وتُمسح كلمة المرور |
| 3 | اختيار 01-12-2026 ثم 05-12-2026 | يتغير سعر ILS من 3.2482 إلى 3.2839 |
| 4 | تحويل 100 USD إلى ILS بأسعار 05-12 | ‎328.3900 ILS‎ |
| 5 | الضغط على تبديل العملات بعد الحالة 4 | ‎30.4516 USD‎ |
| 6 | إدخال مبلغ سالب أو نص ثم الضغط على تحويل | رسالة خطأ، ولا يظهر ناتج |
| 7 | إضافة USD إلى ILS للمفضلة مرتين | صف واحد فقط |
| 8 | النقر المزدوج على صف في المفضلة | تفتح شاشة التحويل بالزوج نفسه |
| 9 | النقر المزدوج على رأس العمود | لا يحدث شيء |
| 10 | رسم ILS من 01-12 إلى 05-12 | خمس نقاط، وأعلى سعر 3.2904 |
| 11 | اختيار تاريخ بداية بعد تاريخ النهاية | رسالة خطأ |
| 12 | استيراد ملف تالف مع ملف سليم | يُستورد السليم وتظهر رسالة عن التالف |
| 13 | تسجيل الخروج ثم الدخول | المفضلة فارغة |

## المراجع

- [JavaScriptSerializer](https://learn.microsoft.com/dotnet/api/system.web.script.serialization.javascriptserializer)
- [SortedList](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedlist-2)
- [Form.TopLevel](https://learn.microsoft.com/dotnet/api/system.windows.forms.form.toplevel)
- [DataGridView.CellDoubleClick](https://learn.microsoft.com/dotnet/api/system.windows.forms.datagridview.celldoubleclick)
- [ListControl.FormatString](https://learn.microsoft.com/dotnet/api/system.windows.forms.listcontrol.formatstring)
- [Chart](https://learn.microsoft.com/dotnet/api/system.windows.forms.datavisualization.charting.chart)

</div>
