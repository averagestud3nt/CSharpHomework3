using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ConsoleApp1
{
    internal class HomeWork4
    {
        // #1
        static void Main(string[] args)
        {
            //    Vector3D vector = new Vector3D(1,2,3);
            //    Vector3D vector2 = new Vector3D(1,2,3);

            //    Console.WriteLine((vector + vector2));
            //    Console.WriteLine((vector - vector2));
            //    Console.WriteLine((vector * vector2));

            // #2 
            //DecimalNumber number = new DecimalNumber(100);
            //DecimalNumber number2 = new DecimalNumber(100);
            //DecimalNumber number3 = new DecimalNumber(100);

            //number.toBinary();
            //number2.toOctal();
            //number3.toHexadecimal();

            //Console.WriteLine(number);
            //Console.WriteLine(number2);
            //Console.WriteLine(number3);

            // #3

            //RGBColor color = new RGBColor(1, 101, 90);

            //color.toHex();
        }



        
    }

    // #1
    //public class Vector3D
    //{
    //    int m_x;
    //    int m_y;
    //    int m_z;

    //    public Vector3D() : this(0,0,0) {}
    //    public Vector3D(int x, int y, int z)
    //    {
    //        m_x = x;
    //        m_y = y;
    //        m_z = z;
    //    }

    //    public static Vector3D operator *(Vector3D lhv, Vector3D rhv)
    //    {
    //        Vector3D result = new  Vector3D(lhv.m_x * rhv.m_x, lhv.m_y * rhv.m_y, lhv.m_z * rhv.m_z);
    //        return result;
    //    }

    //    public static Vector3D operator +(Vector3D lhv, Vector3D rhv)
    //    {
    //        Vector3D result = new Vector3D(lhv.m_x + rhv.m_x, lhv.m_y + rhv.m_y, lhv.m_z + rhv.m_z);
    //        return result;
    //    }
    //    public static Vector3D operator -(Vector3D lhv, Vector3D rhv)
    //    {
    //        Vector3D result = new Vector3D(lhv.m_x - rhv.m_x, lhv.m_y - rhv.m_y, lhv.m_z - rhv.m_z);
    //        return result;
    //    }

    //    public override string ToString()
    //    {
    //        return $"{m_x},{m_y},{m_z}";
    //    }
    //}

    // #2

    //public class DecimalNumber
    //{
    //    int m_number;

    //    public DecimalNumber() : this(0) {}
    //    public DecimalNumber(int number)
    //    {
    //        m_number = number;
    //    }

    //    public void toBinary()
    //    {
    //        string temp = Convert.ToString(m_number, 2);
    //        m_number = Convert.ToInt32(temp);
    //    }

    //    public void toOctal()
    //    {
    //        string temp = Convert.ToString(m_number, 8);
    //        m_number = Convert.ToInt32(temp);
    //    }

    //    public void toHexadecimal()
    //    {
    //        string temp = Convert.ToString(m_number, 16);
    //        m_number = Convert.ToInt32(temp);
    //    }

    //    public override string ToString()
    //    {
    //        return $"{m_number}";
    //    }
    //}

    //public class RGBColor
    //{
    //    int m_value1;
    //    int m_value2;
    //    int m_value3;

    //    public RGBColor() : this(0,0,0) {}
    //    public RGBColor(int red, int green, int blue)
    //    {
    //        m_value1 = red;
    //        m_value2 = green;
    //        m_value3 = blue;
    //    }

    //    public void toHex()
    //    {
    //        Console.WriteLine($"{m_value1:X2},{m_value2:X2},{m_value3:X2}");
    //    }

    //    public void toHSL()
    //    {
    //        double max = Math.Max(m_value1, Math.Max(m_value2,m_value3));
    //        double min = Math.Min(m_value1, Math.Min(m_value2,m_value3));

    //        double deltaOfMaxNMin = max - min;

    //        double lightness = (max + min) / 2.0;

    //        double hue;
    //        double saturation; 
    //        if (Math.Abs(deltaOfMaxNMin) < 0.0001)
    //        {
    //            hue = 0;
    //            saturation = 0;
    //        }
    //        else
    //        {
    //            if (lightness < 0.5)
    //            {
    //                saturation = deltaOfMaxNMin / (max + min);
    //            }
    //            else
    //            {
    //                saturation = deltaOfMaxNMin / (2.0 - max - min);
    //            }

    //            if (Math.Abs(m_value1 - max) < 0.0001)
    //            {
    //                hue = (m_value2 - m_value3) / deltaOfMaxNMin;
    //            }
    //            else if (Math.Abs(m_value2 - max) < 0.0001)
    //            {
    //                hue = 2.0 + (m_value3 - m_value1) / deltaOfMaxNMin;
    //            }
    //            else
    //            {
    //                hue = 4.0 + (m_value1 - m_value2) / deltaOfMaxNMin;
    //            }

    //            hue *= 60.0;

    //            if (hue < 0)
    //            {
    //                hue += 360.0;
    //            }
    //        }
    //        m_value1 = Convert.ToInt32(lightness);
    //        m_value2 = Convert.ToInt32(hue);
    //        m_value3 = Convert.ToInt32(saturation);
    //    }

    //    public void toCYMK()
    //    {
    //        Convert.ToDouble(1.000);
    //        float rNormalized = m_value1 / 255f;
    //        float gNormalized = m_value1 / 255f;
    //        float bNormalized = m_value1 / 255f;

    //        // Black (K) is calculated
    //        float k = 1 - Math.Max(Math.Max(rNormalized, gNormalized), bNormalized);

    //        float c;
    //        float m;
    //        float y;

    //        if (k == 1.0f)
    //        {
    //            // If black is 100%, then cyan, magenta, and yellow are 0%
    //            c = 0;
    //            m = 0;
    //            y = 0;
    //        }
    //        else
    //        {
    //            // Cyan, Magenta, Yellow are calculated from R, G, B, and K
    //            c = (1 - rNormalized - k) / (1 - k);
    //            m = (1 - gNormalized - k) / (1 - k);
    //            y = (1 - bNormalized - k) / (1 - k);
    //        }

    //        m_value1 = Convert.ToInt32(c);
    //        m_value2= Convert.ToInt32(m);
    //        m_value3 = Convert.ToInt32(y);
    //    }

    //    public override string ToString()
    //    {
    //        return $"{m_value1},{m_value2},{m_value3}";
    //    }
    //}
}
    