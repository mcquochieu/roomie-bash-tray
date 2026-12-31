using System;
using System.Windows.Automation;
using A=System.Windows.Automation.AutomationElement;
partial class Helper {
 internal const string PendingLabel="Chờ duyệt";
 internal const string PendingMessage="Chờ duyệt • Chưa thấy nút. Kiểm tra cuộc trò chuyện có chấm vàng.";
 static readonly Condition PendingNode=new AndCondition(
     new PropertyCondition(A.NameProperty,PendingLabel,PropertyConditionFlags.IgnoreCase),
     new OrCondition(new PropertyCondition(A.ControlTypeProperty,ControlType.Text),
                     new PropertyCondition(A.ControlTypeProperty,ControlType.Button),
                     new PropertyCondition(A.ControlTypeProperty,ControlType.Group)));
 internal static bool HeaderPending(A root){return HeaderPending(root,root.FindAll(TreeScope.Descendants,PendingNode));}
 static bool HeaderPending(A root,AutomationElementCollection nodes){
     var frame=root.Current.BoundingRectangle;
     if(frame.IsEmpty||frame.Width<=0||frame.Height<=0)return false;
     foreach(A n in nodes){
         if(!String.Equals(n.Current.Name,PendingLabel,StringComparison.OrdinalIgnoreCase))continue;
         var rect=n.Current.BoundingRectangle;
         if(rect.IsEmpty||rect.Width<=0||rect.Height<=0||!frame.Contains(rect))continue;
         if(rect.Left+rect.Width/2>=frame.Left+frame.Width*0.55 &&
            rect.Top+rect.Height/2<=frame.Top+Math.Min(210,frame.Height*0.32))return true;
     }
     return false;
 }
 const string PendingAlert="RoomieHome báo Chờ duyệt. Mở cuộc trò chuyện có chấm vàng để kiểm tra.";
 void ObservePending(bool pendingStatus){
     if(pendingStatus){
         if(!pendingSeen){pendingSeen=true;pendingSince=uptime.ElapsedMilliseconds;}
         if(!pendingNotified && uptime.ElapsedMilliseconds-pendingSince>=12000){
             pendingNotified=true;Warn(PendingAlert);
         }
     }else{pendingSeen=false;pendingNotified=false;}
 }
 bool pendingSeen,pendingNotified;
 long pendingSince;
}
