/*
    time: n
    space:1
*/
public class Solution {
    public bool LemonadeChange(int[] bills) {
        /*
            change = 5 or 15
            when 5
        */

        int cost = 5;
        int five = 0;
        int ten = 0;
        int twen = 0;
        
        for(int i = 0; i < bills.Length; i ++){
            int change = bills[i] - cost;
            if(change == 5){
                if(five == 0){
                    return false;
                }
                else{
                    five --;
                }
            }
            else if(change == 15){
                if(ten > 0 && five > 0){
                    ten --;
                    five --;
                }
                else if(ten == 0 && five >= 3){
                    five -= 3;
                }
                else{
                    return false;
                }
            }
            if(bills[i] == 5){
                five ++;
            }
            else if(bills[i] == 10){
                ten ++;
            }
            else{
                twen ++;
            }

            
        }
        
        return true;
    }
}