public class Solution {
    public int FindMaxConsecutiveOnes(int[] nums) {
        int len = nums.Length;
        int c = 0;
        int max = 0;
        for(int i = 0 ; i < len ; i++)
        {
            if(nums[i] == 1)
            {
                c++;
            }
            else
            {
                c = 0;
            }
            if(c > max)
            {
                max = c;
            }
        }
        return max;
    }
}