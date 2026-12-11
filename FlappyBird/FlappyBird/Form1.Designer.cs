
namespace FlappyBird
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.fb_bird = new System.Windows.Forms.PictureBox();
            this.fb_ground = new System.Windows.Forms.PictureBox();
            this.gametimer = new System.Windows.Forms.Timer(this.components);
            this.StartGame = new System.Windows.Forms.Button();
            this.fb_pipedown = new System.Windows.Forms.PictureBox();
            this.fb_pipeup = new System.Windows.Forms.PictureBox();
            this.fb_pipeup2 = new System.Windows.Forms.PictureBox();
            this.fb_pipedown2 = new System.Windows.Forms.PictureBox();
            this.fb_pipedown3 = new System.Windows.Forms.PictureBox();
            this.fb_pipeup3 = new System.Windows.Forms.PictureBox();
            this.score = new System.Windows.Forms.Label();
            this.SettingsButton = new System.Windows.Forms.Button();
            this.ExitButton = new System.Windows.Forms.Button();
            this.PlayAgain = new System.Windows.Forms.Button();
            this.menu = new System.Windows.Forms.Button();
            this.test = new System.Windows.Forms.Label();
            this.test2 = new System.Windows.Forms.Label();
            this.test3 = new System.Windows.Forms.Label();
            this.test4 = new System.Windows.Forms.Label();
            this.test5 = new System.Windows.Forms.Label();
            this.level = new System.Windows.Forms.Label();
            this.flyby_test = new System.Windows.Forms.Label();
            this.pipescore = new System.Windows.Forms.Label();
            this.losetext = new System.Windows.Forms.Label();
            this.pb_coin = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.fb_bird)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_ground)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_pipedown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_pipeup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_pipeup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_pipedown2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_pipedown3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_pipeup3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_coin)).BeginInit();
            this.SuspendLayout();
            // 
            // fb_bird
            // 
            this.fb_bird.BackColor = System.Drawing.Color.Transparent;
            this.fb_bird.Image = global::FlappyBird.Properties.Resources.bird1;
            this.fb_bird.Location = new System.Drawing.Point(29, 149);
            this.fb_bird.Name = "fb_bird";
            this.fb_bird.Size = new System.Drawing.Size(43, 23);
            this.fb_bird.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.fb_bird.TabIndex = 0;
            this.fb_bird.TabStop = false;
            this.fb_bird.Visible = false;
            // 
            // fb_ground
            // 
            this.fb_ground.Image = global::FlappyBird.Properties.Resources.flappy_bird_ground_short;
            this.fb_ground.Location = new System.Drawing.Point(-3, 331);
            this.fb_ground.Name = "fb_ground";
            this.fb_ground.Size = new System.Drawing.Size(1000, 36);
            this.fb_ground.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.fb_ground.TabIndex = 1;
            this.fb_ground.TabStop = false;
            // 
            // gametimer
            // 
            this.gametimer.Enabled = true;
            this.gametimer.Interval = 20;
            this.gametimer.Tick += new System.EventHandler(this.gametimer_Tick);
            // 
            // StartGame
            // 
            this.StartGame.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.StartGame.BackgroundImage = global::FlappyBird.Properties.Resources.fb_button_bg;
            this.StartGame.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.StartGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StartGame.Font = new System.Drawing.Font("Bahnschrift", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartGame.ForeColor = System.Drawing.Color.Black;
            this.StartGame.Location = new System.Drawing.Point(193, 68);
            this.StartGame.Name = "StartGame";
            this.StartGame.Size = new System.Drawing.Size(140, 53);
            this.StartGame.TabIndex = 1;
            this.StartGame.Text = "Играть";
            this.StartGame.UseVisualStyleBackColor = false;
            this.StartGame.Click += new System.EventHandler(this.StartGame_Click);
            // 
            // fb_pipedown
            // 
            this.fb_pipedown.BackColor = System.Drawing.Color.Transparent;
            this.fb_pipedown.Image = global::FlappyBird.Properties.Resources.pipe;
            this.fb_pipedown.Location = new System.Drawing.Point(830, 220);
            this.fb_pipedown.Name = "fb_pipedown";
            this.fb_pipedown.Size = new System.Drawing.Size(60, 223);
            this.fb_pipedown.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.fb_pipedown.TabIndex = 3;
            this.fb_pipedown.TabStop = false;
            this.fb_pipedown.Visible = false;
            // 
            // fb_pipeup
            // 
            this.fb_pipeup.BackColor = System.Drawing.Color.Transparent;
            this.fb_pipeup.Image = global::FlappyBird.Properties.Resources.pipedown;
            this.fb_pipeup.Location = new System.Drawing.Point(830, -124);
            this.fb_pipeup.Name = "fb_pipeup";
            this.fb_pipeup.Size = new System.Drawing.Size(60, 231);
            this.fb_pipeup.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.fb_pipeup.TabIndex = 3;
            this.fb_pipeup.TabStop = false;
            this.fb_pipeup.Visible = false;
            // 
            // fb_pipeup2
            // 
            this.fb_pipeup2.BackColor = System.Drawing.Color.Transparent;
            this.fb_pipeup2.Image = global::FlappyBird.Properties.Resources.pipedown;
            this.fb_pipeup2.Location = new System.Drawing.Point(1057, -94);
            this.fb_pipeup2.Name = "fb_pipeup2";
            this.fb_pipeup2.Size = new System.Drawing.Size(60, 231);
            this.fb_pipeup2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.fb_pipeup2.TabIndex = 3;
            this.fb_pipeup2.TabStop = false;
            this.fb_pipeup2.Visible = false;
            // 
            // fb_pipedown2
            // 
            this.fb_pipedown2.BackColor = System.Drawing.Color.Transparent;
            this.fb_pipedown2.Image = global::FlappyBird.Properties.Resources.pipe;
            this.fb_pipedown2.Location = new System.Drawing.Point(1057, 246);
            this.fb_pipedown2.Name = "fb_pipedown2";
            this.fb_pipedown2.Size = new System.Drawing.Size(60, 223);
            this.fb_pipedown2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.fb_pipedown2.TabIndex = 3;
            this.fb_pipedown2.TabStop = false;
            this.fb_pipedown2.Visible = false;
            // 
            // fb_pipedown3
            // 
            this.fb_pipedown3.BackColor = System.Drawing.Color.Transparent;
            this.fb_pipedown3.Image = global::FlappyBird.Properties.Resources.pipe;
            this.fb_pipedown3.Location = new System.Drawing.Point(1282, 194);
            this.fb_pipedown3.Name = "fb_pipedown3";
            this.fb_pipedown3.Size = new System.Drawing.Size(60, 223);
            this.fb_pipedown3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.fb_pipedown3.TabIndex = 3;
            this.fb_pipedown3.TabStop = false;
            this.fb_pipedown3.Visible = false;
            // 
            // fb_pipeup3
            // 
            this.fb_pipeup3.BackColor = System.Drawing.Color.Transparent;
            this.fb_pipeup3.Image = global::FlappyBird.Properties.Resources.pipedown;
            this.fb_pipeup3.Location = new System.Drawing.Point(1282, -141);
            this.fb_pipeup3.Name = "fb_pipeup3";
            this.fb_pipeup3.Size = new System.Drawing.Size(60, 223);
            this.fb_pipeup3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.fb_pipeup3.TabIndex = 3;
            this.fb_pipeup3.TabStop = false;
            this.fb_pipeup3.Visible = false;
            // 
            // score
            // 
            this.score.AutoSize = true;
            this.score.BackColor = System.Drawing.Color.Transparent;
            this.score.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.score.Location = new System.Drawing.Point(245, 9);
            this.score.Name = "score";
            this.score.Size = new System.Drawing.Size(30, 31);
            this.score.TabIndex = 5;
            this.score.Text = "0";
            this.score.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.score.Visible = false;
            // 
            // SettingsButton
            // 
            this.SettingsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.SettingsButton.BackgroundImage = global::FlappyBird.Properties.Resources.fb_button_bg;
            this.SettingsButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.SettingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SettingsButton.Font = new System.Drawing.Font("Bahnschrift", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SettingsButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.SettingsButton.Location = new System.Drawing.Point(193, 127);
            this.SettingsButton.Name = "SettingsButton";
            this.SettingsButton.Size = new System.Drawing.Size(140, 52);
            this.SettingsButton.TabIndex = 2;
            this.SettingsButton.Text = "Настройки";
            this.SettingsButton.UseVisualStyleBackColor = false;
            this.SettingsButton.Click += new System.EventHandler(this.SettingsButton_Click);
            // 
            // ExitButton
            // 
            this.ExitButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.ExitButton.BackgroundImage = global::FlappyBird.Properties.Resources.fb_button_bg;
            this.ExitButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ExitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButton.Font = new System.Drawing.Font("Bahnschrift", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ExitButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ExitButton.Location = new System.Drawing.Point(193, 214);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ExitButton.Size = new System.Drawing.Size(140, 52);
            this.ExitButton.TabIndex = 3;
            this.ExitButton.Text = "Выйти";
            this.ExitButton.UseVisualStyleBackColor = false;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // PlayAgain
            // 
            this.PlayAgain.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.PlayAgain.BackgroundImage = global::FlappyBird.Properties.Resources.fb_button_bg;
            this.PlayAgain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PlayAgain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PlayAgain.Font = new System.Drawing.Font("Bahnschrift", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PlayAgain.ForeColor = System.Drawing.Color.Black;
            this.PlayAgain.Location = new System.Drawing.Point(155, 192);
            this.PlayAgain.Name = "PlayAgain";
            this.PlayAgain.Size = new System.Drawing.Size(220, 52);
            this.PlayAgain.TabIndex = 535345;
            this.PlayAgain.Text = "Играть снова";
            this.PlayAgain.UseVisualStyleBackColor = false;
            this.PlayAgain.Visible = false;
            this.PlayAgain.Click += new System.EventHandler(this.PlayAgain_Click);
            // 
            // menu
            // 
            this.menu.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.menu.BackgroundImage = global::FlappyBird.Properties.Resources.fb_button_bg;
            this.menu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.menu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menu.Font = new System.Drawing.Font("Bahnschrift", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.menu.ForeColor = System.Drawing.Color.Black;
            this.menu.Location = new System.Drawing.Point(212, 125);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(105, 52);
            this.menu.TabIndex = 345345;
            this.menu.Text = "Меню";
            this.menu.UseVisualStyleBackColor = false;
            this.menu.Visible = false;
            this.menu.Click += new System.EventHandler(this.menu_Click);
            // 
            // test
            // 
            this.test.AutoSize = true;
            this.test.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.test.Location = new System.Drawing.Point(1249, 25);
            this.test.Name = "test";
            this.test.Size = new System.Drawing.Size(51, 20);
            this.test.TabIndex = 535346;
            this.test.Text = "label1";
            // 
            // test2
            // 
            this.test2.AutoSize = true;
            this.test2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.test2.Location = new System.Drawing.Point(1249, 51);
            this.test2.Name = "test2";
            this.test2.Size = new System.Drawing.Size(51, 20);
            this.test2.TabIndex = 535347;
            this.test2.Text = "label2";
            // 
            // test3
            // 
            this.test3.AutoSize = true;
            this.test3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.test3.Location = new System.Drawing.Point(1249, 87);
            this.test3.Name = "test3";
            this.test3.Size = new System.Drawing.Size(51, 20);
            this.test3.TabIndex = 535346;
            this.test3.Text = "label1";
            // 
            // test4
            // 
            this.test4.AutoSize = true;
            this.test4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.test4.Location = new System.Drawing.Point(1249, 113);
            this.test4.Name = "test4";
            this.test4.Size = new System.Drawing.Size(51, 20);
            this.test4.TabIndex = 535347;
            this.test4.Text = "label2";
            // 
            // test5
            // 
            this.test5.AutoSize = true;
            this.test5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.test5.Location = new System.Drawing.Point(1397, 25);
            this.test5.Name = "test5";
            this.test5.Size = new System.Drawing.Size(51, 20);
            this.test5.TabIndex = 535346;
            this.test5.Text = "label1";
            // 
            // level
            // 
            this.level.AutoSize = true;
            this.level.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.level.Location = new System.Drawing.Point(1336, 153);
            this.level.Name = "level";
            this.level.Size = new System.Drawing.Size(51, 20);
            this.level.TabIndex = 535347;
            this.level.Text = "label2";
            // 
            // flyby_test
            // 
            this.flyby_test.AutoSize = true;
            this.flyby_test.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.flyby_test.Location = new System.Drawing.Point(1249, 152);
            this.flyby_test.Name = "flyby_test";
            this.flyby_test.Size = new System.Drawing.Size(51, 20);
            this.flyby_test.TabIndex = 535347;
            this.flyby_test.Text = "label2";
            // 
            // pipescore
            // 
            this.pipescore.AutoSize = true;
            this.pipescore.BackColor = System.Drawing.Color.Transparent;
            this.pipescore.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pipescore.Location = new System.Drawing.Point(556, 9);
            this.pipescore.Name = "pipescore";
            this.pipescore.Size = new System.Drawing.Size(30, 31);
            this.pipescore.TabIndex = 5;
            this.pipescore.Text = "0";
            this.pipescore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pipescore.Visible = false;
            // 
            // losetext
            // 
            this.losetext.AutoSize = true;
            this.losetext.BackColor = System.Drawing.Color.Transparent;
            this.losetext.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.losetext.Location = new System.Drawing.Point(189, 40);
            this.losetext.Name = "losetext";
            this.losetext.Size = new System.Drawing.Size(169, 20);
            this.losetext.TabIndex = 535348;
            this.losetext.Text = "1234567890123456";
            this.losetext.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.losetext.Visible = false;
            // 
            // pb_coin
            // 
            this.pb_coin.BackColor = System.Drawing.Color.Transparent;
            this.pb_coin.BackgroundImage = global::FlappyBird.Properties.Resources.coin1;
            this.pb_coin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pb_coin.Location = new System.Drawing.Point(470, 149);
            this.pb_coin.Name = "pb_coin";
            this.pb_coin.Size = new System.Drawing.Size(50, 30);
            this.pb_coin.TabIndex = 535349;
            this.pb_coin.TabStop = false;
            this.pb_coin.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(534, 361);
            this.Controls.Add(this.pb_coin);
            this.Controls.Add(this.losetext);
            this.Controls.Add(this.flyby_test);
            this.Controls.Add(this.level);
            this.Controls.Add(this.test4);
            this.Controls.Add(this.test5);
            this.Controls.Add(this.test2);
            this.Controls.Add(this.test3);
            this.Controls.Add(this.test);
            this.Controls.Add(this.ExitButton);
            this.Controls.Add(this.SettingsButton);
            this.Controls.Add(this.menu);
            this.Controls.Add(this.PlayAgain);
            this.Controls.Add(this.StartGame);
            this.Controls.Add(this.pipescore);
            this.Controls.Add(this.score);
            this.Controls.Add(this.fb_ground);
            this.Controls.Add(this.fb_pipeup3);
            this.Controls.Add(this.fb_pipeup2);
            this.Controls.Add(this.fb_pipeup);
            this.Controls.Add(this.fb_pipedown3);
            this.Controls.Add(this.fb_pipedown2);
            this.Controls.Add(this.fb_pipedown);
            this.Controls.Add(this.fb_bird);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Flappy_Bird";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.fb_bird)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_ground)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_pipedown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_pipeup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_pipeup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_pipedown2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_pipedown3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fb_pipeup3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_coin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox fb_bird;
        private System.Windows.Forms.PictureBox fb_ground;
        private System.Windows.Forms.Timer gametimer;
        private System.Windows.Forms.Button StartGame;
        private System.Windows.Forms.PictureBox fb_pipedown;
        private System.Windows.Forms.PictureBox fb_pipeup;
        private System.Windows.Forms.PictureBox fb_pipeup2;
        private System.Windows.Forms.PictureBox fb_pipedown2;
        private System.Windows.Forms.PictureBox fb_pipedown3;
        private System.Windows.Forms.PictureBox fb_pipeup3;
        private System.Windows.Forms.Label score;
        private System.Windows.Forms.Button SettingsButton;
        private System.Windows.Forms.Button ExitButton;
        private System.Windows.Forms.Button PlayAgain;
        private System.Windows.Forms.Button menu;
        private System.Windows.Forms.Label test;
        private System.Windows.Forms.Label test2;
        private System.Windows.Forms.Label test3;
        private System.Windows.Forms.Label test4;
        private System.Windows.Forms.Label test5;
        private System.Windows.Forms.Label level;
        private System.Windows.Forms.Label flyby_test;
        private System.Windows.Forms.Label pipescore;
        private System.Windows.Forms.Label losetext;
        private System.Windows.Forms.PictureBox pb_coin;
    }
}

