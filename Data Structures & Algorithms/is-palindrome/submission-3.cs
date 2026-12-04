public class Solution {
    public bool IsPalindrome(string s) {
        string filtered = new string(s.Where(char.IsLetterOrDigit).ToArray()).ToLower();     

        int i = 0; 
        int j = filtered.Length - 1; 

        while (i<j) {  
            if (filtered[i] != filtered[j]) { 
                return false;
            }  
            i++; 
            j--;
        }  

        return true;

        


    }
}
