namespace EPT
{
    public class TConfig
    {

        public string SQLip { get; set; } = "192.168.1.248"; //数据库地址

        public string SQLport { get; set; } = "port";//数据库端口

        public string SQLname { get; set; } = "dbname";//数据库名称

        public string SQLuser { get; set; } = "mysqluser";//数据库用户

        public string SQLpass { get; set; } = "useyourpassword";//数据库密码

        public int otexp { get; set; } = 150;//1~30级每级升级经验

        public int tsexp { get; set; } = 300;//30~60级每级升级经验

        public int xnexp { get; set; } = 450;//60~90级每级升级经验

        public int nexp { get; set; } = 600;//90级每级升级经验

        public int espacae { get; set; } = 80;//逃离设施增加经验(设零禁用)

        public int killexp { get; set; } = 20;//杀死人类增加经验(设零禁用)

        public int killscpexp { get; set; } = 100;//杀死SCP增加经验(设零禁用)
        
    }
}
