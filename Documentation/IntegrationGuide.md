# راهنمای ادغام اسکریپت‌های دانشگاهی

## فایل‌های افزوده‌شده
- `Assets/Scripts/University/PersianGameUI.cs`: نگاشت متن‌های UI قدیمی به متن فارسی.
- `Assets/Scripts/University/UniversityLevelProgress.cs`: ذخیره ستاره‌ها و بازکردن مرحله بعد برای ۸ مرحله.

## ادغام پیشرفت مراحل
در نقطه‌ای از منطق برد که نتیجه مرحله قطعی می‌شود، متد زیر را صدا بزنید:
```csharp
UniversityLevelProgress.CompleteLevel(currentLevel, starsEarned);
```
در صفحه انتخاب مرحله، برای فعال/غیرفعال‌کردن دکمه هر مرحله:
```csharp
button.interactable = UniversityLevelProgress.IsUnlocked(levelNumber);
```

این اسکریپت‌ها عمداً کلاس‌های `Bird`، `GameManager`، `Pig` و منطق SpringJoint2D را تغییر نمی‌دهند. ادغام نهایی باید پس از انتقال صحنه‌ها و Prefabها و در Unity 2022 انجام شود.
