/*
    time: On
    space:1
*/
public class BestTimeToSellStockII122 {
    public int MaxProfit(int[] prices) {
        /*
            7,1,5,2,6,4
            left    right    profit     action 
            7       1        0          right > left->update both   
            1       5        +4          right ++
                    2        +1          right ++
                    6        +5                    
            2       6        8
            7,1,b,c,d,e
            pro1 = b - 1
            pro2 = d - c
            total = b - 1 + d - c = d - 1 + b - c
            pro3 = d - 1
            total > pro3 when there is a loss

            7,1,b,c,d,e
            pro1 = b - 1 + c - b + d - c + e - d = e - 1
            pro2 = e - 1
            add to profit if there is a rise
        */
        int profit = 0;
        for(int i = 1; i < prices.Length; i ++){
            if(prices[i] - prices[i - 1] > 0){
                profit += prices[i] - prices[i - 1];
            }
        }

        return profit;
    }
}