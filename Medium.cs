using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problemsolving
{
    internal class Medium
    {
        // النقطة الاولى فى Medium
        public int[] Sumtotarget(int[] nums, int target)
        {
            int sum = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    sum = nums[i] + nums[j];
                    if (sum == target)
                    {
                        return new int[] { i, j };
                    }
                }
            }
            return Array.Empty<int>();
        }
        // النقطة الاولى فى Medium
        public int[] TwoSum(int[] nums, int target)
        {
            Dictionary<int, int> result = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];

                if (result.ContainsKey(complement))
                {
                    return new int[] { result[complement], i };
                }

                if (!result.ContainsKey(nums[i]))
                {
                    result.Add(nums[i], i);
                }
            }


            return Array.Empty<int>();
        }
        // النقطة الثانية فى Medium
        public bool palindrome(int num)
        {
            //عمل سلسلتين من النصوص لمقارنة الحروف من البداية والنهاية
            //مثال 12321  نقارن 1 مع 1 و 2 مع 2 و 3 مع 3
            string a = num.ToString();
            string b = num.ToString();
            //عمل حلقة تكرارية بنصف العدد الصحيح من حروف السلسلة للمقارنة بين الحروف
            //اذا كانت الحروف غير متطابقة نرجع false
            for (int i = 0; i < a.Length/2 ; i++)
            {
                //الدورة الاولى i=0 نقارن اول حرف مع اخر حرف
                //الدورة الثانية i=1 نقارن ثاني حرف مع ثاني حرف من النهاية
                if (a[i] != b[a.Length - 1 - i])
                {
                    return false;
                }
            }   
            return true;
        }
        // النقطة الثالثة فى Medium
        public List<int> Mergeandarrange2list(List<int> list1, List<int> list2)
        {
            for (int i = 0; i < list2.Count; i++)
            {
                list1.Add(list2[i]);
            }
            list1.Sort();
            return list1;
        }
        // النقطة الثالثة فى Medium
        public List<string> Mergeandarrange2list(List<string> list1, List<string> list2)
        {
            for (int i = 0; i < list2.Count; i++)
            {
                list1.Add(list2[i]);
            }
            list1.Sort();
            return list1;
        }
        // النقطة الرابعة فى Medium
        public int[] nums(int[] nums)
        {
            int[] newnum = nums.Distinct().ToArray();
            Array.Sort(newnum);
            return newnum;
        }
        // النقطة الخامسة فى Medium
        public int[] deleliment(int[] nums, int val)
        {
            int[] newnum = nums.Where(x => x != val).ToArray();
            return newnum;

        }
        // النقطة السادسة فى Medium
        public int lengthlastelement(string lle)
        {
            lle = lle.Trim();
            string[] lastelement = lle.Split(' ');
            return lastelement[lastelement.Length - 1].Length;

        }
        // النقطة السابعة فى Medium
        public int  Sqrt(int  x)
        {
            string strx = Math.Sqrt(x).ToString ();
            return Convert .ToInt32 ( strx.Substring(0, strx.IndexOf('.'))); 
        }
        // النقطة التاسعة فى Medium
        public int returnindex(int[] arr, int target)
        {
            int num = -1;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == target)
                {
                    num= i;
                    return i;
                }
            }
            if (num == -1)
            {
                for (int j = 0; j < arr.Length; j++)
                {
                    if (arr[j] > target)
                    {
                        num = j;
                        for (int k = j; k < arr.Length - j; k++)
                        {
                            arr[k + 1] = arr[k];
                        }
                        arr[j] = target;
                        return j;
                    }
                }
            }
                return 0;
        }
        // النقطة العاشرة فى Medium
        public string elementappearssingle(string[] s)
        {
            for (int i =0;i< s.Length - 1; i+=2)
            {
                if (s[i] != s[i+1])
                {
                    if (s[i+1]== s[i+2])
                    {
                        return s[i].ToString ();
                    }
                    return s[i+1].ToString ();
                }
            }
            return (s[s.Length - 1]).ToString ();
        }
        // النقطة الثانية عشر فى Medium
        public string majorityelement(string[] s)
        {
            int count = 1;
            for(int i = 0; i< s.Length - 1;)
            {
                for (int r=i+1; r< s.Length-1 ; r++)
                {
                    if (s[i] == s[r])
                    {
                        count+=1;
                        if ( count>=s.Length )
                        {
                            return s[i].ToString();  
                        }

                    }
                }
            }
            return null;
        }
        // النقطة السابعة عشر فى Medium
        public int missingnumber(int[] nums)
        {
            int[] newnum = nums;
            Array.Sort(newnum);
            for (int i = 0; i < newnum.Length; i++)
            {
                if (newnum[i] != newnum[i+1]-1)
                {
                    return newnum[i]+1;
                  
                }
            }
            return 0;
        }

       

        // النقطة الثامنة عشر فى Medium
        public int[] moveall0totheend(int[] nums)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] == 0)
                {
                    for (int j = i; j < nums.Length - 1; j++)
                    {
                        nums[j] = nums[j + 1];
                    }
                    nums[nums.Length - 1] = 0;
                }
            }
            return nums;
        }


    }
}
