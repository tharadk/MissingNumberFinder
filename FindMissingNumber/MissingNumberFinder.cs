using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindMissingNumber
{
    public sealed class MissingNumberFinder : IMissingNumberFinder
    {
        public int Find(int[] nums)
        {
            
            int n = nums.Length;
            if (n > 0)
            {
                for (int i = nums[0]; i <= nums[0]+ n; i++)
                {
                    bool found = false;
                    foreach (var num in nums)
                    {
                        if (num == i)
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                        return i;
                }
            }
            return -1; 
        
        }
    }
}
