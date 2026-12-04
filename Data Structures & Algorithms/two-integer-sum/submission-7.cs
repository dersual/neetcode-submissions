public class Solution {
    public int[] TwoSum(int[] nums, int target) {  
        int[] ret = [];
        var seen = new Dictionary<int, int>();  
        for (var i = 0; i < nums.Length; i++) { 
            var difference = target - nums[i];  
            Console.WriteLine(difference);
            if (seen.TryGetValue(difference, out int prevIndex)){   
                ret = [prevIndex, i]; 
                break;
            } else { 
                seen[nums[i]] = i;
            }
        } 
        return ret;
    }
}
