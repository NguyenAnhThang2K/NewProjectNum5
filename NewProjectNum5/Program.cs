// Bài tập buổi 5

//Bài 01 : kiểm tra số chẵn / lẻ

Console.WriteLine("Nhập vào một số nguyên: ");
int number = int.Parse(Console.ReadLine());
if (number % 2 == 0)
{
    Console.WriteLine("Số chẵn");
}
else
{
    Console.WriteLine("Số lẻ");
}

//Bài 02 : so sánh 2 số

Console.WriteLine("Nhập vào số thứ nhất: ");
int number1 = int.Parse(Console.ReadLine());
Console.WriteLine("Nhập vào số thứ hai: ");
int number2 = int.Parse(Console.ReadLine());
if (number1 > number2)
{
    Console.WriteLine("Số thứ nhất lớn hơn số thứ hai");
}
else if (number1 < number2)
{
    Console.WriteLine("Số thứ nhất nhỏ hơn số thứ hai");
}
else
{
    Console.WriteLine("Hai số bằng nhau");
}

//Bài 03 : KIểm tra số dương / âm / 0

Console.WriteLine("Nhập vào một số nguyên: ");
number = int.Parse(Console.ReadLine());
if (number > 0)
{
    Console.WriteLine("Số nguyên dương");
}
else if (number < 0)
{
    Console.WriteLine("Số nguyên âm");
}
else
{
    Console.WriteLine("Số 0");
}

//Bài 04 : Kiểm tra tuổi

Console.WriteLine("Nhập vào tuổi của bạn: ");
int age = int.Parse(Console.ReadLine());
if (age < 18)
{
    Console.WriteLine("Bạn chưa đủ tuổi");
}
else
{
    Console.WriteLine("Bạn đã đủ tuổi");
}

//Bài 06 : Tính tiền điện

Console.WriteLine("Nhập số điện (kWh): ");
double kwh = double.Parse(Console.ReadLine());
double tien = 0;

// Tính tiền điện đơn giản
if (kwh <= 50)
{
    tien = kwh * 1500;
    Console.WriteLine($"Số tiền điện phải trả: {tien:N0} VND");
}
else
{
    tien = kwh * 2000;
    Console.WriteLine($"Số tiền điện phải trả: {tien:N0} VND");
}

//Bài 07 : Kiểm tra năm nhuận

Console.Write("Nhập số năm muốn kiểm tra: ");
int year = int.Parse(Console.ReadLine());

// Năm nhuận nếu chia hết cho 400 HOẶC (chia hết cho 4 và không chia hết cho 100)
if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
{
    Console.WriteLine("Năm nhuận");
}
else
{
    Console.WriteLine("Năm không nhuận");
}

//Bài 08 : Ngày trong tuần

Console.Write("Nhập số ngày trong tuần (1-7): ");
int day = int.Parse(Console.ReadLine());

switch (day)
{
    case 1:
        Console.WriteLine("Thứ Hai"); break;
    case 2:
        Console.WriteLine("Thứ Ba"); break;
    case 3:
        Console.WriteLine("Thứ Tư"); break;
    case 4:
        Console.WriteLine("Thứ Năm"); break;
    case 5:
        Console.WriteLine("Thứ Sáu"); break;
    case 6:
        Console.WriteLine("Thứ Bảy"); break;
    case 7:
        Console. WriteLine("Chủ Nhật"); break;
    default:    
        Console.WriteLine("Số không hợp lệ"); break;
}

//Bài 09 : Menu đơn giản 

Console.WriteLine("===== MENU =====");
Console.WriteLine("1. Xem thông tin");
Console.WriteLine("2. Cài đặt");
Console.WriteLine("3. Thoát ra");
Console.Write("Vui lòng chọn (1-3): ");
int choice = int.Parse(Console.ReadLine());

switch (choice)
{
    case 1:
        Console.WriteLine("Bạn đã chọn: Xem thông tin");
        break;
    case 2:
        Console.WriteLine("Bạn đã chọn: Cài đặt");
        break;
    case 3:
        Console.WriteLine("Đang thoát chương trình...");
        break;
    default:
        Console.WriteLine("Lựa chọn không hợp lệ!");
        break;
}

//Bài 10 : Giải phương trình bậc 1 (cx + d = 0)

Console.WriteLine("Giải phương trình bậc 1: cx + d = 0");
Console.Write("Nhập hệ số c: ");
double c = double.Parse(Console.ReadLine());

Console.Write("Nhập số hạng d: ");
double d = double.Parse(Console.ReadLine());

if (c == 0)
{
    if (d == 0)
    {
        Console.WriteLine("Phương trình có vô số nghiệm.");
    }
    else
    {
        Console.WriteLine("Phương trình vô nghiệm.");
    }
}
else
{
    double x = -d / c;
    Console.WriteLine($"Phương trình có nghiệm duy nhất x = {x}");
}

//Bài 11 : Tính BMI

Console.Write("Nhập cân nặng (kg): ");
double weight = double.Parse(Console.ReadLine());

Console.Write("Nhập chiều cao (m): ");
double height = double.Parse(Console.ReadLine());

double bmi = weight / (height * height);

Console.WriteLine($"Chỉ số BMI của bạn là: {bmi:F2}");

if (bmi < 18.5)
{
    Console.WriteLine("Thiếu cân");
}
else if (bmi < 25)
{
    Console.WriteLine("Bình thường");
}
else if (bmi < 30)
{
    Console.WriteLine("Thừa cân");
}
else if (bmi < 40)
{
    Console.WriteLine("Béo phì");
}



