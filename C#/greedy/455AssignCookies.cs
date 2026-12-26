/*
    time: nlogn
    space: 1
*/
public class AssignCookies455 {
    public int FindContentChildren(int[] g, int[] s) {
        // sort
        Array.Sort(g);
        Array.Sort(s);

        /*
            7 8 9 10
            5 6 7 8
        */

        // empty arrays
        if(g.Length == 0 || s.Length == 0){
            return 0;
        }
        int curChild = 0;
        int curCookie = 0;
        int fitCount = 0;
        while(curChild <= g.Length - 1 && curCookie <= s.Length - 1){
            if(g[curChild] <= s[curCookie]){
                fitCount ++;
                curChild ++;
                curCookie ++;
            }
            else{
                curCookie ++;
            }

        }
        return fitCount;
    }
}