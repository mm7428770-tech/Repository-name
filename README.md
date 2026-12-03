# Taibah University - Web Application Development 2 (Lab Solutions)
## جامعة طيبة - كلية علوم وهندسة الحاسب الآلي - قسم نظم المعلومات

هذا المجلد يحتوي على الحلول البرمجية الكاملة والتطبيق العملي لجميع لابات مقرر **Web Application Development 2** طبقاً لملف الـ Lab Manual المعتمد بدون أي خروج عن المنهج.

---

### محتويات المجلد:
1. **`TaibahWebDev/`**: مشروع الويب المتكامل (ASP.NET Core MVC + Entity Framework Core + Web API + Sessions) يغطي اللابات من 1 إلى 7.
2. **`TaibahMauiApp/`**: تطبيق الهاتف والمنصات المتعددة (.NET MAUI) يغطي اللابات 8 و 9 و 10.
3. **`database_setup.sql`**: سكربت قواعد البيانات SQL Server الشامل لإنشاء جميع الجداول والبيانات التجريبية لجميع اللابات.
4. **`Taibah_WebDev_Lab_Tests.postman_collection.json`**: ملف اختبارات Postman الجاهز للاستيراد للاب 11.

---

### جدول حل تتبع أخطاء الديباجر (Lab 2 Debugger Table):

| step | Error Type | Expected mg value | Actual mg value | Comments |
| :---: | :---: | :---: | :---: | :--- |
| **0** | **Syntax error** | `fname, lname` | *(Error)* | المتغيرات غير معرفة إذا لم تطابق معاملات الدالة `Not defined` |
| **0** | **Runtime error** | `null check` | *(Crash / Exception)* | يحدث عند تمرير قيم `null` غير معالجة أو أخطاء تحويل البيانات |
| **1** | *(Normal)* | `Aiman ` | `Aiman ` | **√** (تم تخزين الاسم الأول) |
| **2** | *(Normal)* | `Aiman ahmad ` | `Aiman ahmad ` | **√** (تم دمج الاسم الأخير بنجاح) |
| **3** | *(Normal)* | `Aiman turani aiman@edu,com ` | `Aiman turani aiman@edu,com ` | **√** (تم دمج البريد الإلكتروني) |
| **4** | *(Normal)* | `Aiman turani aiman@edu,com university ` | `Aiman turani aiman@edu,com university ` | **√** (تم دمج المستوى التعليمي) |
| **5** | **Logical error** | `Aiman turani aiman@edu,com university male Married: false` | `male Married: false` | **خطأ منطقي**: تم استخدام معامل الإسناد `=` بدلاً من `+=` مما مسح كل النصوص السابقة |

---

### رسائل الخطأ المطلوبة في Lab 3:
1. **تغيير اسم قاعدة البيانات (Change the database name)**:
   - `Cannot open database "xyz" requested by the login. The login failed.`
2. **تغيير اسم الجدول (Change the table name)**:
   - `Invalid object name 'phones'`
3. **تغيير نوع بيانات الحقل (Change a table attribute data type)**:
   - `Conversion failed when converting the varchar value to data type int.`

---

### دليل تسليم Lab 11 (Repository, Testing, and Deployment):

#### Part 1: GitHub Repository
المجلد يحتوي الآن على ملف `.gitignore` مهيأ لتجاهل ملفات البناء المؤقتة (`bin/`, `obj/`, `.vs/`).
لرفع المشروع على GitHub (بعد تثبيت Git وتسجيل الدخول لحسابك):
```powershell
cd "C:\Users\خالد\.gemini\antigravity\scratch\TaibahWebDevLabs"
git init
git add .
git commit -m "Initial commit - Taibah Web Dev Labs 1-12"
git branch -M main
git remote add origin https://github.com/<USERNAME>/<REPO_NAME>.git
git push -u origin main
```
- لتطبيق خطوات التعديل والـ Pull/Clone في اللاب: عدّل أي سطر في `TaibahWebDev/Views/Home/Login.cshtml` ثم نفّذ `git commit` و `git push`، وفي مجلد آخر نفّذ `git clone` ثم عدّل وادفع `git push` واسحب التحديثات بالأمر `git pull`.

#### Part 2: Testing Using Postman
1. شغّل مشروع الويب `TaibahWebDev`:
   ```powershell
   cd "C:\Users\خالد\.gemini\antigravity\scratch\TaibahWebDevLabs\TaibahWebDev"
   dotnet run
   ```
2. افتح برنامج **Postman** واضغط **Import** واختر الملف:
   `Taibah_WebDev_Lab_Tests.postman_collection.json`
3. اضغط **Run collection** لتشغيل الاختبارات الآلية (`pm.test`) والتحقق من نجاح جميع الطلبات:
   - `1. Login Page (GET)`
   - `2. Successful Login (POST)`
   - `3. Book API (Search by Category - Lab 7)`
   - `4. BK API - Insert New Item (POST - Lab 7)`
   - `5. BK API - Get All Items (GET - Lab 7)`

#### Part 3: Deployment (Azure / MyWindowsHosting)
1. أنشئ قاعدة بيانات SQL على الاستضافة (Azure أو MyWindowsHosting) واتصل بها عبر **SQL Server Management Studio (SSMS)**.
2. نفّذ الجداول من ملف `database_setup.sql` (بدءاً من القسم 1 بعد اختيار قاعدة البيانات).
3. حدّث جملة الاتصال `WebApplication4Context` في ملف `TaibahWebDev/appsettings.json`.
4. انشر المشروع من Visual Studio (Right-Click -> **Publish** باستخدام `FolderProfile`) أو عبر الأمر:
   ```powershell
   dotnet publish -c Release
   ```

---

### قائمة التحقق النهائية لـ Lab 12 (Revision & Final Submission):
- **Labs 1–7 (`TaibahWebDev`)**: جاهزة بالكامل (MVC, EF Core, Search/Joins, Sessions/Cookies, Shopping Cart, Web API + Swagger + CORS).
- **Labs 8–10 (`TaibahMauiApp`)**: جاهزة بالكامل (TabBar Navigation, Registration, WebView, ListView, Calendar SwipeView, Pizza Shop, SQL Server + Local Fallback + الصور).
- **Lab 11**: ملف `.gitignore` وملف اختبارات `Postman` وملف النشر `FolderProfile.pubxml` جاهزة ومختبرة.

---
*Verified GitHub Clone, Commit, Push & Pull workflow for Lab 11 Part 1.*
