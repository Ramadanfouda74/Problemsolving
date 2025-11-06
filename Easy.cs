using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problemsolving
{
    internal class Easy
    {
        public int Addingtwonumbers(int firstnum, int secondnum) => firstnum + secondnum;
        public int ConvertMinutesToSeconds(int minutes) => minutes * 60;
        public int NextNumber(int num) => num + 1;
        public double AreaofTriangle(double baseLength, double height) => ((baseLength * 0.5) * height);
        // باعتبار كل سنة فيها 365 يوم فقط لا تأخذ في الاعتبار السنوات الكبيسة
        public int convsertyearstodays(int years) => years * 365;
        public int FirstElement(int[] numbers) => numbers[0];
        public int voltage(int voltage, int current) => voltage * current;
        public int convertHoursToSeconds(int hours) => hours * 3600;
        public double perimeterrectangle (double length, double width) => 2 * (length + width);

        public string joinstring (string a) => "The text that was written is" + " " + a ;
        public bool lessorequalzero (int num)=> num <= 0;
        public int Multiplynumberbyitself(int num) => num*num;

        //Given an n-sided regular polygon n, return the total sum of internal angles(in degrees).
        public int sumofinternalangles(int angle) =>  (angle - 2) * 180;
        public int scorbasketball(int doubl,int tripartite) => (doubl*2)+(tripartite*3) ;
        public string concatinate2string(string Name)
        {
            string Result = Name + "Edabit";
            return Result;
        }
        public bool sum2numless100(double fnum, double snum) => fnum + snum < 100;

        public int[] createarry(int num) 
        {
            int[] arr = new int[num];
            for (int i = 0; i < num; i++)
            {
                arr[i] = i + 1;
            }
            return arr;
        }
        public int legscount(int chickens, int secows, int pigs) =>   (chickens * 2) + (secows * 4) + (pigs * 4);

        public bool andopertor(bool a, bool b) => a && b;  
        public int pointcount(int win, int draw, int loss)=> (win * 3) + (draw * 1) + (loss * 0);







    }
}
