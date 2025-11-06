namespace Problemsolving
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region easy
            Easy easy = new Easy();
            Console.WriteLine($"{easy.Addingtwonumbers(5, 10)}");
            Console.WriteLine($"{easy.ConvertMinutesToSeconds(5)}");
            Console.WriteLine($"{easy.NextNumber (5)}");
            Console.WriteLine($"{easy.AreaofTriangle(5, 10)}");
            Console.WriteLine($"{easy.convsertyearstodays(10)}");
            Console.WriteLine($"{easy.FirstElement(new int[] { 1, 2, 3, 4, 5 })}");
            Console.WriteLine($"{easy.voltage(220, 2)}");
            Console.WriteLine($"{easy.convertHoursToSeconds(2)}");
            Console.WriteLine($"{easy.perimeterrectangle(5, 10)}");
            Console.WriteLine($"{easy.joinstring("Hello world")}");
            Console.WriteLine($"{easy.lessorequalzero(-1)}");
            Console.WriteLine($"{easy.Multiplynumberbyitself(5)}"); 
            Console.WriteLine($"{easy.sumofinternalangles(5)}");
            Console.WriteLine($"{easy.scorbasketball(5, 3)}");
            Console.WriteLine($"{easy.concatinate2string("Hello")}");
            Console .WriteLine($"{easy.sum2numless100(40, 50)}");
            Console.WriteLine("[" + string.Join(", ", easy.createarry(5)) + "]");
            Console.WriteLine($"{easy.legscount(2, 3, 5)}");
            Console.WriteLine($"{easy.andopertor(true, true)}");
            Console.WriteLine($"{easy.pointcount(5, 2, 1)}");
            #endregion
            //////////////////////////////////////////////////////////////
            #region medium
            Medium medium = new Medium();
            Console.WriteLine("[" + string.Join(", ", medium.TwoSum(new int[] { 2, 7, 11, 15 }, 9)) + "]");
            Console.WriteLine("[" + string.Join(", ", medium.Sumtotarget(new int[] { 2, 7, 11, 15 }, 13)) + "]");
            Console.WriteLine($"{medium.palindrome(223322)}");
            Console .WriteLine("[" + string.Join(", ", medium.Mergeandarrange2list(new List<int> { 1, 3, 5,11 }, new List<int> { 2, 4, 6,11, })) + "]");
            Console .WriteLine ("[" + string.Join(", ", medium.Mergeandarrange2list(new List<string> { "a", "c", "e","z" }, new List<string> { "b", "d", "f","y" })) + "]");
            Console .WriteLine("[" + string.Join(", ", medium.nums( new int[] { 5, 3, 2, 8, 1,1 })) + "]");
            Console .WriteLine("[" + string.Join(", ", medium.deleliment(new int[] { 3, 2, 2, 3 }, 3)) + "]");
            Console .WriteLine ($" {medium.lengthlastelement ("hello eraa soft")}");
            Console .WriteLine ($" {medium.Sqrt (8)}");
            Console .WriteLine ($"[" + string.Join(", ", medium.returnindex (new int[] { 1, 3, 4, 6, 9 }, 5)) + "]");
            Console.WriteLine($"{medium.elementappearssingle(new string[] { "1", "1", "3", "3", "5", "7", "7" })}");
            Console.WriteLine ($"{medium.majorityelement (new string[] { "apple", "banana", "apple", "apple", "orange", "banana", "apple" })}");
            Console.WriteLine ($"{medium.missingnumber (new int[] { 3, 0, 1,2,5 })}");
            Console.WriteLine ($"[" + string.Join(", ", medium.moveall0totheend (new int[] { 0, 1, 0, 3, 12 })) + "]");
            #endregion 
        }
    }
}
