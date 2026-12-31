class AlertTests {
 static int n;
 static void Check(bool ok){if(!ok)throw new System.Exception("case "+n); n++;}
 static void Main(){
 var g=new WarningGate();
 Check(!g.Due(null,0,0));
 Check(!g.Due("slow",1,30000));
 Check(!g.Due("slow",30000,30000));
 Check(g.Due("slow",30001,30000));
 Check(!g.Due("slow",90000,30000));
 Check(!g.Due(null,91000,0));
 Check(g.Due("slow",92000,0));
 Check(g.Due("urgent",92001,0));
 foreach(string s in new[]{"RoomieHome đang thu nhỏ.","Có nhiều cửa sổ","Có nhiều nút","Chưa rõ kết quả.","Giao diện thay đổi","Hộp thoại có nhiều yêu cầu."}) Check(Helper.Issue(s)!=null);
 foreach(string s in new[]{"Đã gửi thao tác","Chạy nền • Đang chờ nút","Đang tạm dừng theo phiên Windows.","Chưa nhận diện RoomieHome."}) Check(Helper.Issue(s)==null);
 System.Console.WriteLine(n+" alert checks passed");
 }
}
