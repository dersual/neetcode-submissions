public class Solution {
    public int LongestConsecutive(int[] nums) {
        int ret = 0;  
        var set = new HashSet<int>(nums);

        foreach (int num in set) { 
            if (set.Contains(num - 1) ) { 
                continue;
            } else {  
                int seq = 1; 
                while(set.Contains(num + seq)) {  
                    seq += 1;
                } 
                ret = Math.Max(seq, ret);
            }
        } 
        return ret;
    }
}
