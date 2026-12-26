using System.Runtime.InteropServices;

namespace Practice_C_Sharp_ConsoleApp
{
    public class Program
    {
        [DllImport("user32.dll")]
        static extern int MessageBox(IntPtr hWnd, String text, String caption, uint type);

        public static IList<IList<int>> ThreeSum(int[] nums)
        {
            var result = new List<IList<int>>();

            if (nums.Length == 3)
            {
                if (nums[0] + nums[1] + nums[2] == 0)
                    result.Add(new List<int>(nums));

                return result;
            }

            Array.Sort(nums, (a, b) => a - b);

            //if (nums[0] > 0 || nums[nums.Length - 1] < 0) return result;

            int left = 0;
            int right = 0;
            int sum = 0;

            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] > 0) return result;

                left = i + 1;
                right = nums.Length - 1;
                while (left < right)
                {
                    sum = nums[i] + nums[left] + nums[right];
                    if (sum > 0)
                    {
                        right--;
                    }
                    else if (sum < 0)
                    {
                        left++;
                    }
                    else if (sum == 0)
                    {
                        result.Add([nums[i], nums[left], nums[right]]);

                        left++;

                        while (left < right && nums[left] == nums[left - 1]) left++;
                    }
                }

                while (i < nums.Length - 2 && nums[i] == nums[i + 1]) i++;
            }
            return result;
        }

        public static void Main(string[] args)
        {
            // MessageBox(IntPtr.Zero, "Hello, World!", "Message Box", 0);
            //int[] nums = { -1, 0, 1, 2, -1, -4 };
            int[] nums = { 5, 2, 8, 1 };
            string result = "[" + string.Join(", ", ThreeSum(nums).Select(sublist => "[" + string.Join(", ", sublist) + "]")) + "]";
            Console.WriteLine(result);
            

        }        
    }


}
