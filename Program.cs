using System;

class Program
{
    static void Main()
    {
        // 1. int 型別
        int a = 10; // 整數
        Console.WriteLine($"int: {a}");

        // 2. double 型別
        double b = 3.14; // 浮點數
        Console.WriteLine($"double: {b}");

        // 3. float 型別
        float c = 2.5f; // 浮點數 (需加 f)
        Console.WriteLine($"float: {c}");

        // 4. decimal 型別
        decimal d = 100.5m; // 高精度浮點數 (需加 m)
        Console.WriteLine($"decimal: {d}");

        // 5. bool 型別
        bool e = true; // 布林值
        Console.WriteLine($"bool: {e}");

        // 6. char 型別
        char f = 'A'; // 字元
        Console.WriteLine($"char: {f}");

        // 7. string 型別
        string g = "Hello"; // 字串
        Console.WriteLine($"string: {g}");

        // 8. var 型別 (自動推斷)
        var h = 123;
        Console.WriteLine($"var: {h}");

        // 9. object 型別 (所有型別的基礎)
        object i = "物件";
        Console.WriteLine($"object: {i}");

        // 10. int 運算
        int j = a + 5;
        Console.WriteLine($"int 運算: {j}");

        // 11. double 運算
        double k = b * 2;
        Console.WriteLine($"double 運算: {k}");

        // 12. float 運算
        float l = c / 2;
        Console.WriteLine($"float 運算: {l}");

        // 13. decimal 運算
        decimal m = d - 50.5m;
        Console.WriteLine($"decimal 運算: {m}");

        // 14. bool 運算
        bool n = !e;
        Console.WriteLine($"bool 運算: {n}");

        // 15. char 運算
        char o = (char)(f + 1);
        Console.WriteLine($"char 運算: {o}");

        // 16. string 運算
        string p = g + " World";
        Console.WriteLine($"string 運算: {p}");

        // 17. var 運算
        var q = h * 2;
        Console.WriteLine($"var 運算: {q}");

        // 18. object 運算 (需轉型)
        object r = (int)h + 10;
        Console.WriteLine($"object 運算: {r}");

        // 19. int 宣告不賦值
        int s;
        s = 20;
        Console.WriteLine($"int 宣告後賦值: {s}");

        // 20. double 宣告不賦值
        double t;
        t = 6.28;
        Console.WriteLine($"double 宣告後賦值: {t}");

        // 21. float 宣告不賦值
        float u;
        u = 1.5f;
        Console.WriteLine($"float 宣告後賦值: {u}");

        // 22. decimal 宣告不賦值
        decimal v;
        v = 200.5m;
        Console.WriteLine($"decimal 宣告後賦值: {v}");

        // 23. bool 宣告不賦值
        bool w;
        w = false;
        Console.WriteLine($"bool 宣告後賦值: {w}");

        // 24. char 宣告不賦值
        char x;
        x = 'B';
        Console.WriteLine($"char 宣告後賦值: {x}");

        // 25. string 宣告不賦值
        string y;
        y = "C#";
        Console.WriteLine($"string 宣告後賦值: {y}");

        // 26. var 宣告不賦值 (不可行)
        // var z; // 錯誤: 必須初始化

        // 27. object 宣告不賦值
        object aa;
        aa = 1234;
        Console.WriteLine($"object 宣告後賦值: {aa}");

        // 28. int 轉 double
        double ab = a;
        Console.WriteLine($"int 轉 double: {ab}");

        // 29. double 轉 int (需強制轉型)
        int ac = (int)b;
        Console.WriteLine($"double 轉 int: {ac}");

        // 30. string 轉 int
        string ad = "100";
        int ae = int.Parse(ad);
        Console.WriteLine($"string 轉 int: {ae}");

        // 31. int 轉 string
        string af = a.ToString();
        Console.WriteLine($"int 轉 string: {af}");

        // 32. bool 轉 string
        string ag = e.ToString();
        Console.WriteLine($"bool 轉 string: {ag}");

        // 33. char 轉 int
        int ah = f;
        Console.WriteLine($"char 轉 int: {ah}");

        // 34. int 轉 char
        char ai = (char)65;
        Console.WriteLine($"int 轉 char: {ai}");

        // 35. string 轉 double
        string aj = "3.1415";
        double ak = double.Parse(aj);
        Console.WriteLine($"string 轉 double: {ak}");

        // 36. double 轉 string
        string al = b.ToString();
        Console.WriteLine($"double 轉 string: {al}");

        // 37. string 轉 bool
        string am = "true";
        bool an = bool.Parse(am);
        Console.WriteLine($"string 轉 bool: {an}");

        // 38. bool 轉 int
        int ao = e ? 1 : 0;
        Console.WriteLine($"bool 轉 int: {ao}");

        // 39. int 轉 bool
        int ap = 0;
        bool aq = ap != 0;
        Console.WriteLine($"int 轉 bool: {aq}");

        // 40. string 轉 char
        string ar = "Z";
        char as_ = ar[0];
        Console.WriteLine($"string 轉 char: {as_}");

        // 41. char 轉 string
        string at = f.ToString();
        Console.WriteLine($"char 轉 string: {at}");

        // 42. var 轉 int
        var au = 50;
        int av = au;
        Console.WriteLine($"var 轉 int: {av}");

        // 43. object 轉 string
        object aw = "物件字串";
        string ax = aw.ToString();
        Console.WriteLine($"object 轉 string: {ax}");

        // 44. object 轉 int
        object ay = 77;
        int az = (int)ay;
        Console.WriteLine($"object 轉 int: {az}");

        // 45. int 最大值
        int ba = int.MaxValue;
        Console.WriteLine($"int 最大值: {ba}");

        // 46. int 最小值
        int bb = int.MinValue;
        Console.WriteLine($"int 最小值: {bb}");

        // 47. double 最大值
        double bc = double.MaxValue;
        Console.WriteLine($"double 最大值: {bc}");

        // 48. double 最小值
        double bd = double.MinValue;
        Console.WriteLine($"double 最小值: {bd}");

        // 49. string 判斷空值
        string be = "";
        bool bf = string.IsNullOrEmpty(be);
        Console.WriteLine($"string 判斷空值: {bf}");

        // 50. bool 判斷
        bool bg = (a > 5);
        Console.WriteLine($"bool 判斷: {bg}");
    }
}
