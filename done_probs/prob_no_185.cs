//https://leetcode.com/problems/dota2-senate/?envType=study-plan-v2&envId=leetcode-75

public class Solution {
    public string PredictPartyVictory(string senate) {
        int cR = senate.Count(s => s == 'R'); //normal loop is is better but am building a habbit
        int cD = senate.Length - cR;
        int mR = 0; //muted R count
        int mD = 0;

        Queue<char> Q = new Queue<char>(senate);
        while(cR > 0 && cD > 0 && Q.Count() > 0){
            char tmp = Q.Dequeue();
            if( tmp == 'R'){
                if(mR == 0){
                    mD++;
                    Q.Enqueue(tmp); //will vote again but he is at end of vote q now
                } else {
                    mR--;
                    cR--;
                }
            }
            if(tmp == 'D'){
                if(mD == 0){
                    mR++;
                    Q.Enqueue(tmp); //will vote again but he is at end of vote q now
                } else {
                    mD --;
                    cD--;
                }
            }
        }
        
        return cR > cD ? "Radiant" : "Dire";
    }
}