# معمارية المشروع وفلو الطلبات

هذا الملف يشرح طريقة انتقال الطلب داخل Clinic Management API، ولماذا قسمنا المسؤوليات بهذا الشكل.

## الفكرة العامة

بدل ما يحتوي الـController على التحقق من قواعد العمل والتعامل المباشر مع قاعدة البيانات، نقسم المسؤوليات إلى طبقات:

1. **Controller**: يستقبل HTTP request، يقرأ route/body، ويرجع HTTP response مناسبًا.
2. **DTO**: يحدد شكل البيانات المسموح استقبالها أو إرجاعها عبر الـAPI.
3. **Service**: ينفذ قواعد العمل، مثل التأكد من وجود المريض أو أن وقت الحجز متاح.
4. **Repository**: ينفذ استعلامات قاعدة البيانات الخاصة بنوع معين من البيانات.
5. **Unit of Work**: يجمع الـRepositories التي تستخدم نفس `DbContext`، ويوفر نقطة حفظ واحدة عبر `SaveAsync()`.
6. **DbContext / EF Core**: يتتبع التغييرات وينفذها على قاعدة البيانات.

الفكرة ليست إضافة طبقات لمجرد الإضافة؛ كل طبقة لها سبب واضح، ويسهل اختبارها وتغييرها دون وضع كل شيء داخل Controller واحد.

## فلو إضافة تاريخ مرضي

مثال الطلب:

```http
POST /api/patients/3/medical-history
```

```json
{
  "type": "Allergy",
  "description": "Allergy to penicillin"
}
```

الفلو:

1. `PatientMedicalHistoryController` يستقبل `patientId` من الرابط وبيانات النوع والوصف من الـbody.
2. `[ApiController]` يتحقق تلقائيًا من قواعد الـDTO، مثل أن الوصف مطلوب.
3. الـController يستدعي `IPatientMedicalHistoryService`؛ ولا ينشئ Entity أو يحفظها بنفسه.
4. الـService يتأكد من وجود المريض وأنه ليس محذوفًا منطقيًا.
5. الـService ينشئ `PatientMedicalHistory` ويضع `PatientId` من الرابط، وليس من body العميل.
6. الـRepository يضيف الكيان إلى `DbContext`.
7. `SaveAsync()` على `IUnitOfWork` يستدعي حفظ EF Core، فتُكتب البيانات في قاعدة البيانات.
8. الـService يحول الكيان إلى `PatientMedicalHistoryDto`، والـController يرجع الاستجابة.

**لماذا `PatientId` من الرابط؟** لأن سجل التاريخ يُنشأ داخل سياق مريض محدد. عدم أخذ المعرّف من body يقلل فرصة ربطه بمريض آخر بالخطأ.

## فلو عرض حجوزات مريض

مثال:

```http
GET /api/appointments/by-patient/1
```

1. الـController يمرر المعرّف إلى `IAppointmentService`.
2. الـService يتحقق أن المريض موجود وغير محذوف منطقيًا.
3. `AppointmentRepository` يستعلم عن حجوزات المريض ويرتبها حسب `AppointmentDateTime`.
4. `AsNoTracking()` مناسب هنا لأن الاستعلام للقراءة فقط؛ لا نحتاج EF Core لتتبع الكيانات التي لن نعدلها.
5. الـService يحول النتائج إلى DTOs، ثم يرجعها الـController كـ`200 OK`.

إذا كان المريض موجودًا بلا حجوزات، تكون النتيجة قائمة فارغة. وإذا كان غير موجود أو محذوفًا، يرجع الـService `null` والـController يعيد `404 Not Found`.

## فلو الحجز

1. العميل يرسل `POST /api/appointments` ببيانات المريض والطبيب والوقت ونوع الزيارة وسببها.
2. `AppointmentService` يتحقق من وجود المريض والطبيب.
3. يتحقق أن موعد الحجز يقع ضمن التوافر الأسبوعي للطبيب.
4. يتحقق من وجود حجز آخر بحالة `Scheduled` للطبيب نفسه في الوقت نفسه.
5. إذا اجتازت البيانات التحقق، ينشئ الحجز بحالة `Scheduled` ويحفظه عبر `SaveAsync()`.
6. الـController يرجع `201 Created` باستخدام `CreatedAtAction`.

الفحوصات الحالية تمنع حجزًا آخر **في نفس وقت البداية بالضبط**. لم نحدد مدة للزيارة، لذلك لا يكتشف النظام حتى الآن تداخلًا بين وقتين مختلفين مثل 10:00 و10:15.

## فلو إلغاء الحجز

الإلغاء لا يمسح الصف من قاعدة البيانات:

1. `PATCH /api/appointments/{id}/cancel` يستدعي `CancelAsync`.
2. إذا لم يوجد الحجز، تكون النتيجة `404`.
3. إذا كانت حالته ليست `Scheduled`، ترفض الخدمة الانتقال وترجع الـController `409 Conflict`.
4. إذا كانت `Scheduled`، تتغير إلى `Cancelled` ويحفظ `SaveAsync()` التغيير.
5. يبقى الحجز قابلًا للعرض، ولا يعود مانعًا لإعادة حجز الوقت نفسه.

## لماذا نستخدم `IUnitOfWork`؟

كل Repository في الوحدة يستخدم نفس `DbContext`. هذا يجعل تغييرات الطلب الواحد متسقة، ويتيح حفظها من نقطة واضحة واحدة بدل أن يحفظ كل Repository بمفرده.

- `IUnitOfWork`: العقد الذي يعلن الـRepositories وعمليات الحفظ.
- `ClinicUnitOfWork`: التنفيذ الفعلي الذي يحقن `DbContext`.
- Dependency Injection ينشئ الاعتمادات ويمررها؛ فلا ننشئ `DbContext` أو الـRepositories يدويًا داخل Controller.

## حدود المسؤوليات بسرعة

- التحقق من شكل المدخلات: DTO وData Annotations.
- التحقق من قواعد المجال: Service.
- استعلام أو إضافة بيانات: Repository.
- حفظ التغييرات: Unit of Work عبر `SaveAsync()`.
- تحويل النتيجة إلى HTTP status code: Controller.
