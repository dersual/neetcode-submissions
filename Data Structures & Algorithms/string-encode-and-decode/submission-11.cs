

public class Solution {

    public string Encode(IList<string> strs) {
        var encoded = new StringBuilder();

        foreach (string str in strs) { 
            encoded.Append(str.Length).Append('#').Append(str);
        } 
        return encoded.ToString();
    }

    public List<string> Decode(string s) { 
        List<string> ret = new List<string>();

        int i = 0;  
        string digits = "";
        while (i < s.Length) {  
            if (s[i] == '#') {  
                int length = int.Parse(digits) ;
                var str = s.Substring(i+1, length); 
                ret.Add(str); 
                i += length + 1; 
                digits = "";
            } else {  
                           digits += s[i]; 
            i++;
            }
 
        } 
        return ret;
   }
}
