// See https://aka.ms/new-console-template for more information
using System;

namespace LAB2_CarSpeed_01
{
    // คลาสแทนรถ มีคุณสมบัติความเร็วและเมธอดตรวจสอบสถานะความเร็ว
    class Car
    {
        // คุณสมบัติเก็บความเร็วของรถ (กิโลเมตร/ชั่วโมง)
        public int Speed { get; set; }

        // ตัวสร้างรับความเร็วมาเซ็ตให้กับวัตถุ
        public Car(int speed)
        {
            Speed = speed;
        }

        // ตรวจสอบสถานะความเร็วและคืนข้อความผลลัพธ์เป็นสตริง (ภาษาไทย)
        public string CheckSpeedStatus()
        {
            // ใช้ if-else ตามช่วงที่โจทย์กำหนด
            if (Speed < 40)
            {
                return "ช้าเกินไป"; // น้อยกว่า 40
            }
            else if (Speed >= 40 && Speed <= 79)
            {
                return "ความเร็วปกติ"; // 40–79
            }
            else if (Speed >= 80 && Speed <= 119)
            {
                return "เร็ว! ควรระวัง"; // 80–119
            }
            else // Speed >= 120
            {
                return "อันตราย! เกินกำหนด"; // 120 ขึ้นไป
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int speed;

            // วนรอรับค่าความเร็วจากผู้ใช้จนกว่าจะได้รับจำนวนเต็มที่ถูกต้อง
            while (true)
            {
                Console.WriteLine("กรุณาใส่ความเร็วของรถ (กิโลเมตร/ชั่วโมง):");
                string? input = Console.ReadLine();

                // ตรวจสอบว่าผู้ใช้ป้อนค่าและแปลงเป็น int ได้หรือไม่
                if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out speed))
                {
                    break; // หากถูกต้อง ออกจากลูป
                }

                // แจ้งเตือนกรณีป้อนค่าผิด
                Console.WriteLine("ค่าที่ป้อนไม่ถูกต้อง โปรดใส่จำนวนเต็มเท่านั้น");
            }

            // สร้างออบเจ็กต์ Car และเรียกเมธอดเพื่อตรวจสอบสถานะความเร็ว
            var car = new Car(speed);
            string status = car.CheckSpeedStatus();

            // แสดงผลลัพธ์ทางคอนโซล (ข้อความเป็นภาษาไทยตามโจทย์)
            Console.WriteLine(status);
        }
    }
}
