namespace WinForms.Array
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] data = textBox1.Lines;//เก็บแต่ละบรรทัดใน TextBox เป็น array ของ string
            int[] numbers = new int[data.Length]; //สร้าง array ของ int ที่มีขนาดเท่ากับจำนวนบรรทัดใน TextBox 
            for (int i = 0; i < data.Length; i++)//วนลูปผ่าน array ของ string
            {
                if (int.TryParse(data[i], out int number)) //แปลง string เป็น int
                {
                    numbers[i] = number; //เก็บค่าที่แปลงได้ลงใน array ของ int
                }
                else
                {
                    numbers[i] = 0; //ถ้าแปลงไม่ได้ให้เก็บค่าเป็น 0
                }
            }

            int sum = 0;//ตัวแปรเก็บผลรวม
            for (int i = 0; i < numbers.Length; i++)//วนลูปผ่าน array ของ int
            {
                sum += numbers[i]; //บวกค่าทุกตัวใน array ของ int
            }
            double average = (double)sum / numbers.Length; //คำนวณค่าเฉลี่ย
            label3.Text = "จำนวนสมาชิก: " + numbers.Length;//แสดงจำนวนสมาชิกใน array
            label4.Text = "ผลรวม: " + sum; //แสดงผลรวม
            label5.Text = "ค่าเฉลี่ย: " + average;//แสดงค่าเฉลี่ย
            label7.Text = "ค่าสูงสุด: " + numbers.Max(); //แสดงค่าสูงสุด
            label6.Text = "ค่าต่ำสุด: " + numbers.Min(); //แสดงค่าต่ำสุด



        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string[,] data = new string[2, 3]
            {
                { "Rog ally ", "Z1 Gpu 780M","8c/16t RAM 16 GB DDL5Lp" },
                { "Rog ally X", "Z1 Gpu 780M","8c/16t RAM 24 GB DDL5Lp" },

            };
            int rows = data.GetLength(0); //จำนวนแถว
            int cols = data.GetLength(1); //จำนวนคอลัมน์
            string result = "";
            for (int i = 0; i < rows; i++) //วนลูปผ่านแถว
            {
                result += "ข้อมลู Rog ally " + (i + 1) + ": ";
                result += "ชื่อเครื่อง" + data[i, 0] + ", ";
                result += "สเปค GPU: " + data[i, 1] + ", ";
                result += "สเปค CPU/RAM: " + data[i, 2] + Environment.NewLine;//ขึ้นบรรทัดใหม่
            }
            MessageBox.Show(result, "ข้อมูล Rog ally");//แสดงผลลัพธ์ใน MessageBox
            textBox1.Text = result;//แสดงผลลัพธ์ใน TextBox
        }

        private void button3_Click(object sender, EventArgs e)
        {// กำหนด Jagged Array
            int[][] MyArr = new int[][]
            {
            new int[] {1,3,5,7,9},
            new int[] {0,2,4,6},
            new int[] {11,22}
            };

            string output = ""; // ตัวแปรสำหรับเก็บผลลัพธ์ทั้งหมด

            // วนลูปภายนอก: วนไปตามแถวต่างๆ ใน MyArr
            for (int i = 0; i < MyArr.Length; i++)
            {
                int[] row = MyArr[i];

                // 1. สร้างข้อความแสดงค่า Array
                string arrayItems = string.Join(" ", row); // ใช้ string.Join เพื่อรวมตัวเลขในแถวคั่นด้วยช่องว่าง

                // 2. คำนวณผลรวม
                int sum = row.Sum(); // ใช้ LINQ .Sum() คำนวณผลรวมทันที

                // 3. ประกอบข้อความทั้งหมดของชุดนี้
                output += $"เริ่มชุดที่ {i + 1}" + Environment.NewLine;
                output += $"ค่าใน Array ชุดนี้: {arrayItems}" + Environment.NewLine;
                output += $"ผลรวมของตัวเลขในชุดนี้: {sum}" + Environment.NewLine;
                output += "---end---" + Environment.NewLine;
            }

            // แสดงผลลัพธ์ทั้งหมดใน TextBox1
            textBox1.Text = output;
        }
    }
}
