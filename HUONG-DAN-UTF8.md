# H??ng d?n kh?c ph?c l?i hi?n th? ti?ng Vi?t

## V?n ??
Các ký t? ti?ng Vi?t hi?n th? d?u "??" thay vì hi?n th? ?úng (?, ?, â, ê, ô, ?, ?, v.v.)

## Gi?i pháp ?ã th?c hi?n

### 1. **C?u hình UTF-8 trong _Layout.cshtml**
- Thêm meta tag: `<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />`
- ??t `lang="vi"` cho HTML
- Thêm Google Font Roboto h? tr? ti?ng Vi?t

### 2. **C?u hình UTF-8 trong Program.cs**
- Thêm `Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);`
- Cài ??t package: `System.Text.Encoding.CodePages`

### 3. **C?u hình UTF-8 trong Project**
- Thêm `<Utf8Output>true</Utf8Output>` vào file .csproj

### 4. **C?u hình web.config**
- ??m b?o IIS ph?c v? n?i dung v?i encoding UTF-8

## Cách ch?y ?ng d?ng

### Cách 1: S? d?ng file batch (Khuy?n ngh?)
```bash
run-utf8.bat
```

### Cách 2: Ch?y tr?c ti?p
```bash
chcp 65001
cd baitap01
dotnet run
```

### Cách 3: T? Visual Studio
1. M? file b?ng Visual Studio
2. ??m b?o t?t c? file .cshtml ???c l?u v?i encoding UTF-8 (with BOM)
3. Ch?n **File > Advanced Save Options** > ch?n **Unicode (UTF-8 with signature) - Codepage 65001**
4. Nh?n F5 ?? ch?y

## Ki?m tra encoding c?a file trong Visual Studio

1. M? file c?n ki?m tra
2. Vào **File** ? **Advanced Save Options...**
3. ??m b?o ch?n: **Unicode (UTF-8 with signature) - Codepage 65001**
4. Nh?n **OK** và **Save**

## Các file c?n ki?m tra encoding

- ? Views/Shared/_Layout.cshtml
- ? Views/Student/Index.cshtml
- ? Views/Student/ShowKQ.cshtml
- ? Views/Home/Index.cshtml
- ? Controllers/StudentController.cs
- ? Models/Student.cs

## N?u v?n g?p v?n ??

1. **Xóa cache và build l?i:**
```bash
dotnet clean
dotnet build
```

2. **Kh?i ??ng l?i Visual Studio**

3. **Ki?m tra browser:**
   - Nh?n F12 ?? m? Developer Tools
   - Vào tab Network
   - Ki?m tra Response Headers có `Content-Type: text/html; charset=utf-8`

4. **Clear browser cache:**
   - Chrome: Ctrl + Shift + Delete
   - Edge: Ctrl + Shift + Delete
   - Firefox: Ctrl + Shift + Delete

## K?t qu? mong ??i

? "??ng ký sinh viên" hi?n th? ?úng (không ph?i "??ng ký sinh viên")
? T?t c? các ch? ti?ng Vi?t có d?u hi?n th? chính xác
? Form validation messages hi?n th? ti?ng Vi?t ?úng
? Dropdown options hi?n th? ?úng: "Ch?n chuyên ngành", "Công ngh? ph?n m?m", v.v.
