namespace LAB10
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelMethod1 = new Label();
            labelMethod = new Label();
            labelName = new Label();
            textBoxName = new TextBox();
            labelAgeTitle = new Label();
            textBoxAge = new TextBox();
            labelEventTitle = new Label();
            comboBoxEvent = new ComboBox();
            radioButtonOffline = new RadioButton();
            radioButtonOnline = new RadioButton();
            checkBoxNotifications = new CheckBox();
            buttonSubmit = new Button();
            buttonClear = new Button();
            labelResult = new Label();
            SuspendLayout();
            // 
            // labelMethod1
            // 
            labelMethod1.Location = new Point(0, 0);
            labelMethod1.Name = "labelMethod1";
            labelMethod1.Size = new Size(100, 23);
            labelMethod1.TabIndex = 1;
            // 
            // labelMethod
            // 
            labelMethod.Location = new Point(0, 0);
            labelMethod.Name = "labelMethod";
            labelMethod.Size = new Size(100, 23);
            labelMethod.TabIndex = 0;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(262, 9);
            labelName.Name = "labelName";
            labelName.Size = new Size(115, 20);
            labelName.TabIndex = 2;
            labelName.Text = "Имя участника:";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(262, 32);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(233, 27);
            textBoxName.TabIndex = 3;
            // 
            // labelAgeTitle
            // 
            labelAgeTitle.AutoSize = true;
            labelAgeTitle.Location = new Point(262, 62);
            labelAgeTitle.Name = "labelAgeTitle";
            labelAgeTitle.Size = new Size(67, 20);
            labelAgeTitle.TabIndex = 4;
            labelAgeTitle.Text = "Возраст:";
            // 
            // textBoxAge
            // 
            textBoxAge.Location = new Point(262, 85);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(233, 27);
            textBoxAge.TabIndex = 5;
            // 
            // labelEventTitle
            // 
            labelEventTitle.AutoSize = true;
            labelEventTitle.Location = new Point(262, 115);
            labelEventTitle.Name = "labelEventTitle";
            labelEventTitle.Size = new Size(109, 20);
            labelEventTitle.TabIndex = 6;
            labelEventTitle.Text = "Мероприятие:";
            // 
            // comboBoxEvent
            // 
            comboBoxEvent.FormattingEnabled = true;
            comboBoxEvent.Location = new Point(262, 138);
            comboBoxEvent.Name = "comboBoxEvent";
            comboBoxEvent.Size = new Size(233, 28);
            comboBoxEvent.TabIndex = 7;
            comboBoxEvent.SelectedIndexChanged += comboBoxEvent_SelectedIndexChanged;
            // 
            // radioButtonOffline
            // 
            radioButtonOffline.AutoSize = true;
            radioButtonOffline.Location = new Point(262, 172);
            radioButtonOffline.Name = "radioButtonOffline";
            radioButtonOffline.Size = new Size(67, 24);
            radioButtonOffline.TabIndex = 8;
            radioButtonOffline.TabStop = true;
            radioButtonOffline.Text = "Очно";
            radioButtonOffline.UseVisualStyleBackColor = true;
            // 
            // radioButtonOnline
            // 
            radioButtonOnline.AutoSize = true;
            radioButtonOnline.Location = new Point(262, 202);
            radioButtonOnline.Name = "radioButtonOnline";
            radioButtonOnline.Size = new Size(84, 24);
            radioButtonOnline.TabIndex = 9;
            radioButtonOnline.TabStop = true;
            radioButtonOnline.Text = "Онлайн";
            radioButtonOnline.UseVisualStyleBackColor = true;
            // 
            // checkBoxNotifications
            // 
            checkBoxNotifications.AutoSize = true;
            checkBoxNotifications.Location = new Point(262, 232);
            checkBoxNotifications.Name = "checkBoxNotifications";
            checkBoxNotifications.Size = new Size(193, 24);
            checkBoxNotifications.TabIndex = 10;
            checkBoxNotifications.Text = "Получать уведомления";
            checkBoxNotifications.UseVisualStyleBackColor = true;
            // 
            // buttonSubmit
            // 
            buttonSubmit.Location = new Point(137, 262);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(223, 47);
            buttonSubmit.TabIndex = 11;
            buttonSubmit.Text = "Отправить анкету";
            buttonSubmit.UseVisualStyleBackColor = true;
            buttonSubmit.Click += buttonSubmit_Click;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(391, 262);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(223, 47);
            buttonClear.TabIndex = 12;
            buttonClear.Text = "Очистить";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Font = new Font("Segoe UI", 9F);
            labelResult.Location = new Point(283, 312);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(187, 20);
            labelResult.TabIndex = 13;
            labelResult.Text = "Здесь появится результат";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelResult);
            Controls.Add(buttonClear);
            Controls.Add(buttonSubmit);
            Controls.Add(checkBoxNotifications);
            Controls.Add(radioButtonOnline);
            Controls.Add(radioButtonOffline);
            Controls.Add(comboBoxEvent);
            Controls.Add(labelEventTitle);
            Controls.Add(textBoxAge);
            Controls.Add(labelAgeTitle);
            Controls.Add(textBoxName);
            Controls.Add(labelName);
            Controls.Add(labelMethod);
            Controls.Add(labelMethod1);
            Name = "Form1";
            Text = "Знакомство с Windows Forms";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelMethod1;
        private Label labelMethod;
        private Label labelName;
        private TextBox textBoxName;
        private Label labelAgeTitle;
        private TextBox textBoxAge;
        private Label labelEventTitle;
        private ComboBox comboBoxEvent;
        private RadioButton radioButtonOffline;
        private RadioButton radioButtonOnline;
        private CheckBox checkBoxNotifications;
        private Button buttonSubmit;
        private Button buttonClear;
        private Label labelResult;
    }
}
