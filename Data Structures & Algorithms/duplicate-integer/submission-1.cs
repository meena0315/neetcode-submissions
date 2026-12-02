public class Solution {
    public bool hasDuplicate(int[] nums) {
      
      bool res = false; 
      HashSet<int> seen = new HashSet<int>();
      foreach(int num in nums)
      {
        if(!seen.Add(num))
        {
            return true;
        }
      }
    return false;
      
      
      
      
      
      
      
      
      
      
      
      
      
      
      
      
      
      
      
      
      
      
      
      
      
        // bool res = false;
        // int c = 0;
        // for(int i = 0; i < nums.Length ; i++)
        // {
        //     for(int j = i+1 ; j < nums.Length;j++)
        //     {
        //         if( nums[i] == nums[j] )
        //         {
        //            c++;
        //         }
        //     }
        //     if(c > 0)
        //     {
        //         return true;
        //     }
        //     else
        //     {
        //         c = 0;
        //     }
        // }
        // return false;
    }
}