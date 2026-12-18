using System;

// Only thrown by the local focus monitor. Never retry after entering Write, even on an exception.
sealed class FocusBusy42:Exception {
    public FocusBusy42(string why):base(why){}
}
sealed class Retry42 {
    static readonly int[] steps={400,800,1500,2300,3000};
    public DateTime due;
    public int count;
    public bool Pending { get{return count>0;} }
    public bool Schedule(WindowTurn turn,DateTime now){
        if(count>=steps.Length)return false;
        var next=now.AddMilliseconds(steps[count]);
        if(next>=turn.first.AddSeconds(turn.bundle==null?29:54))return false;
        due=next;count++;return true;
    }
    public bool Cancelled(bool unsafeNow,int revision,int latest,bool changedMedia){
        return Pending&&(unsafeNow||revision!=latest||changedMedia);
    }
}
