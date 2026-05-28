using System.Data.SqlTypes;
using System.Security.Cryptography;

namespace WinFormsGame
{
    public partial class Form1 : Form
    {
        Label Money;
        Label Score;
        private int money = 0;
        private int score = 0;
        private Button carro1;
        private Button carro2;
        private Button carro3;
        private Label pacote;
        private Label p1;
        private Label p2;
        private Label p3;
        private Boolean gameStarted = false;
        PictureBox carro;
        int velocidade = 18;
        private PictureBox casa1;
        int colisões = 1;
        

        public Form1()
        {
            //Comandos para mover carro com Teclado
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            CriarCarro();

            //Inicializa components
            InitializeComponent();
            this.Text = "Choose Your Car -Meu miniGame!";
            this.Size = new Size(1000, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(71, 71, 71);

            
            //Veículo 1
            carro1 = new Button();
            carro1.Size = new Size(320, 200);
            //Redimensionar em 165x100
            carro1.Image = Image.FromFile("C:\\Users\\michel\\Documents\\C#\\Game\\WinFormsGame\\WinFormsGame\\car1.jpg");
            p1 = new Label();
            p1.Text = "Carro Esportivo";
            p1.Font = new Font("Arial", 16);
            p1.ForeColor = Color.Yellow;
            p1.BackColor = Color.Black;
            p1.Location = new Point(80, 210);
            p1.AutoSize = true;
            //Adiciona na Tela
            this.Controls.Add(carro1);
            this.Controls.Add(p1);
            //Evento clique
            carro1.Click += ClickouCarro1;

            //Veiculo 2
            carro2 = new Button();
            carro2.Size = new Size(300, 200);
            carro2.Image = Image.FromFile("C:\\\\Users\\\\michel\\\\Documents\\\\C#\\\\Game\\\\WinFormsGame\\\\WinFormsGame\\\\car2.png");
            carro2.Location = new Point(350, 0);
            p2 = new Label();
            p2.Text = "Carro de Corrida";
            p2.Font = new Font("Arial", 16);
            p2.ForeColor = Color.Yellow;
            p2.BackColor = Color.Black;
            p2.Location = new Point(410, 210);
            p2.AutoSize = true;
            //Adiciona na Tela
            this.Controls.Add(carro2);
            this.Controls.Add(p2);
            carro2.Click += ClickouCarro2;

            //Veiculo 3
            carro3 = new Button();
            carro3.Size = new Size(300, 200);
            carro3.Image = Image.FromFile("C:\\Users\\michel\\Documents\\C#\\Game\\WinFormsGame\\WinFormsGame\\car3.png");
            carro3.Location = new Point(680, 0);
            p3 = new Label();
            p3.Text = "Lamborghini";
            p3.Font = new Font("Arial", 16);
            p3.ForeColor = Color.Yellow;
            p3.BackColor = Color.Black;
            p3.Location = new Point(770, 210);
            p3.AutoSize = true;
            this.Controls.Add(p3);
            this.Controls.Add(carro3);
            carro3.Click += ClickouCarro3;

            //Edita os Labels Money e Score
            Money = new Label();
            Score = new Label();
            Money.Text = "Money: " + money;
            Score.Text = "Score: " + score;
            Money.ForeColor = Color.Yellow;
            Score.ForeColor = Color.Yellow;
            Money.Font = new Font("Arial", 15, FontStyle.Bold);
            Score.Font = new Font("Arial", 15, FontStyle.Bold);
            Money.AutoSize = true;
            Score.AutoSize = true;
            this.Controls.Add(Money);
            this.Controls.Add(Score);

            //Cria Casas de Entrega dos Deliverys
            casa1 = new PictureBox();
            casa1.Image = Image.FromFile("C:\\Users\\michel\\Documents\\C#\\Game\\WinFormsGame\\WinFormsGame\\building.png");
            casa1.Size= new Size(160, 165);
            casa1.Location = new Point(100, 10);
            
        }
        private void CriarCarro()
        {
            //cria PictureBox
            carro = new PictureBox();
            carro.Width = 130;
            carro.Height = 100;
            carro.SizeMode = PictureBoxSizeMode.Zoom;
            carro.BackColor = Color.Transparent;
            //Posição Inicial do carro
            carro.Left = 400;
            carro.Top = 700;
            this.Controls.Add(carro);
            carro.Visible = false;

        }
       
        //Método da Escolha do Carro
        public void ClickouCarro1(object sender, EventArgs e)
        {
            
            MessageBox.Show("Escolheu o Carro Esportivo!");
            MessageBox.Show("Velocidade Máxima: 185 km/h");
            
            
            DialogResult quest = MessageBox.Show(
                "Agora você está pronto pra começar?",
                "Começar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if(quest == DialogResult.Yes)
            {
                MessageBox.Show("Pronto vamos acelerar");
                if (!gameStarted)
                {
                    carro.Image = Image.FromFile("C:\\Users\\michel\\Documents\\C#\\Game\\WinFormsGame\\WinFormsGame\\inGameCar1.png");
                    StartGame();
                }
            }
            else
            {
                MessageBox.Show("Continue olhando os Veículos");
            }
            
        }
        //Método da Escolha do Carro2
        public void ClickouCarro2 (object sender, EventArgs e){
            
            MessageBox.Show("Escolheu o Carro de Corrida!");
            MessageBox.Show("Velocidade Máxima: 230 km/h");
            MessageBox.Show("");
            DialogResult quest = MessageBox.Show(
                "Agora você está pronto pra começar?",
                "Começar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if (quest == DialogResult.Yes)
            {
                MessageBox.Show("Pronto vamos acelerar");
                carro.Image = Image.FromFile("C:\\Users\\michel\\Documents\\C#\\Game\\WinFormsGame\\WinFormsGame\\inGameCar.png");
                StartGame();
            }
            else
            {
                MessageBox.Show("Continue olhando os Veículos");
            }
            
        }
        public void ClickouCarro3 (object sender, EventArgs e)
        {
            MessageBox.Show("Escolheu um carro!");
            MessageBox.Show("Velocidade Máxima: 250 km/h");
            MessageBox.Show("Esse carro entrega tudo. É Amarelo e muito bom em curvas");
            DialogResult quest = MessageBox.Show(
               "Agora você está pronto pra começar?",
               "Começar",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
               );
            if (quest == DialogResult.Yes)
            {
                MessageBox.Show("Pronto vamos acelerar");
                carro.Image = Image.FromFile("C:\\Users\\michel\\Documents\\C#\\Game\\WinFormsGame\\WinFormsGame\\inGameCar3.png");
                StartGame();
            }
            else
            {
                MessageBox.Show("Continue olhando os Veículos");
            }
        }
        //Inicializa o Game
       private void StartGame()
        {
            gameStarted = true;
            //Definir valores iniciais do Jogo
            money = 0;
            score = 0;

            this.BackColor = Color.FromArgb(50, 137, 168);
            
            carro1.Visible = false;
            p1.Visible = false;
            carro2.Visible = false;
            p2.Visible = false;
            carro3.Visible = false;
            p3.Visible = false;
            carro.Visible = true;
            this.Controls.Add(casa1);
            
            
        }
        
        public void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            Rectangle posicaoAntiga = carro.Bounds;

            if (e.KeyCode == Keys.A) 
                if(carro.Left > 0) { 
                carro.Left -= velocidade;
                }
            

            if (e.KeyCode == Keys.D)
                if(carro.Right < this.ClientSize.Width) { 
                carro.Left += velocidade;
                }

            if (e.KeyCode == Keys.W)
                if(carro.Top > 0) { 
                carro.Top -= velocidade;
                }

            if (e.KeyCode == Keys.S)
                if(carro.Bottom < this.ClientSize.Height) { 
                carro.Top += velocidade;
                }
            //Quando colidir com a casa exibe a Mensagem
            if (carro.Bounds.IntersectsWith(casa1.Bounds))
            {
                pacote = new Label();
                pacote.Image = Image.FromFile("C:\\Users\\michel\\Documents\\C#\\Game\\WinFormsGame\\WinFormsGame\\package.png");
                pacote.Location = new Point(150, 250);
                pacote.Size = new Size(250, 240);
                
                this.Controls.Add(pacote);
                MessageBox.Show("Casa Esperando Entrega!", "Entregar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                

                DialogResult confirmar;
                confirmar = MessageBox.Show(
                "Deseja Entregar a Encomenda?",
                "Missão Concluiída!",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
                if(confirmar == DialogResult.Yes)
                {

                    money += 100;
                    score += 1000;
                    Money.Text = "Money: " + money;
                    Score.Text = "Score: " + score;
                    Money.Location = new Point(10, 10);
                    Score.Location = new Point(10, 40);
                    MessageBox.Show("Entrega de Carro Realizada!");
                    
                    carro.Left = 400;
                    carro.Top = 700;
                    
                    colisões += 1;
                    casa1.Visible = false;
                    Nivel(colisões);
                }
                else
                {
                    MessageBox.Show("Você tem uma Entrega esperando!\nSeja mais Rápido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    carro.Left = 400;
                    carro.Top = 700;
                    pacote.Visible = false;
                }
                
                
            }
            //Se colidir com a casa o carro para
            if (carro.Bounds.IntersectsWith(casa1.Bounds))
            {
                //Volta pra posição anterior
                carro.Bounds = posicaoAntiga;
            }
            
        }//Fim do método Principal
        public void Nivel (int colisões)
        {
            if(colisões == 2)
            {
                casa1.Image = Image.FromFile("C:\\Users\\michel\\Documents\\C#\\Game\\WinFormsGame\\WinFormsGame\\building2.png");
                casa1.Size = new Size(160, 165);
                casa1.Location = new Point(500, 10);
                casa1.Visible = true;
                pacote.Visible = false;
                this.Controls.Add(casa1);
            }
            if (colisões == 3)
            {
                casa1.Image = Image.FromFile("C:\\Users\\michel\\Documents\\C#\\Game\\WinFormsGame\\WinFormsGame\\building3.png");
                casa1.Size = new Size(160, 165);
                casa1.Location = new Point(500, 10);
                casa1.Visible = true;
                pacote.Visible = false;
                this.Controls.Add(casa1);
            }
            if (colisões == 4)
            {
                casa1.Image = Image.FromFile("C:\\Users\\michel\\Documents\\C#\\Game\\WinFormsGame\\WinFormsGame\\building4.png");
                casa1.Size = new Size(160, 165);
                casa1.Location = new Point(500, 10);
                casa1.Visible = true;
                pacote.Visible = false;
                this.Controls.Add(casa1);
            }
            if (colisões == 5)
            {
                casa1.Image = Image.FromFile("C:\\Users\\michel\\Documents\\C#\\Game\\WinFormsGame\\WinFormsGame\\building5.png");
                casa1.Size = new Size(160, 165);
                casa1.Location = new Point(500, 10);
                casa1.Visible = true;
                pacote.Visible = false;
                this.Controls.Add(casa1);
            }
        }
    }
}

;