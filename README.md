# Accounting System – نظام محاسبي

## English Description

This repository contains my **first C# project**, a desktop accounting system built with Windows Forms and Crystal Reports.  
The system is connected to a SQL Server database and follows a layered architecture (DAL, BL, PL).  
It supports the basic accounting cycle, reporting, user management, and backup/restore operations.

### Features
- **Accounting Entries & Vouchers**
  - Daily journal entries
  - Exchange and receipt vouchers
- **Reports**
  - Trial Balance
  - Balance Sheet
  - Profit & Loss
  - Chart of Accounts
  - Account Statement
- **Administration**
  - Company information management
  - Currency management (local/foreign, exchange rates)
  - Users management (add, edit, delete, roles, status)
  - Connection settings
- **Maintenance**
  - Database backup (.bak)
  - Database restore

### Architecture
- **DAL (Data Access Layer):** Database connection and SQL execution
- **BL (Business Logic):** Accounts, Users, Journal, Bonds, System operations
- **PL (Presentation Layer):** Windows Forms for UI and Crystal Reports for printing

### Requirements
- Visual Studio 2015 or newer
- .NET Framework 4.5 or newer
- SQL Server
- Crystal Reports runtime

---

## الوصف بالعربية

هذا المستودع يحتوي على **أول مشروع لي بلغة C#**، وهو نظام محاسبي مكتبي مبني باستخدام Windows Forms وCrystal Reports.  
النظام مرتبط بقاعدة بيانات SQL Server ويعتمد على هيكلية طبقية (DAL, BL, PL).  
يدعم الدورة المحاسبية الأساسية، التقارير، إدارة المستخدمين، وعمليات النسخ الاحتياطي والاستعادة.

### الميزات
- **القيود والسندات**
  - قيود اليومية
  - سندات الصرف والقبض
- **التقارير**
  - ميزان المراجعة
  - الميزانية العمومية
  - الأرباح والخسائر
  - شجرة الحسابات
  - كشف حساب
- **الإدارة**
  - إدارة بيانات الشركة
  - إدارة العملات (محلية/أجنبية مع أسعار الصرف)
  - إدارة المستخدمين (إضافة، تعديل، حذف، صلاحيات، حالة)
  - إعدادات الاتصال
- **الصيانة**
  - نسخ احتياطي لقاعدة البيانات (.bak)
  - استعادة النسخة الاحتياطية

### الهيكلية
- **DAL (طبقة الوصول للبيانات):** الاتصال بقاعدة البيانات وتنفيذ أوامر SQL
- **BL (طبقة المنطق التجاري):** الحسابات، المستخدمين، القيود، السندات، العمليات العامة
- **PL (طبقة العرض):** واجهات Windows Forms وتقارير Crystal Reports

### المتطلبات
- Visual Studio 2015 أو أحدث
- .NET Framework 4.5 أو أحدث
- SQL Server
- Crystal Reports runtime
