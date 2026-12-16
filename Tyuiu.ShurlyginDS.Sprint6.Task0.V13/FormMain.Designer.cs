namespace Tyuiu.ShurlyginDS.Sprint6.Task0.V13
{
    partial class FormMain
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
            textBoxVarX_SDS = new TextBox();
            textBoxResult_SDS = new TextBox();
            buttonDone_SDS = new Button();
            buttonHelp_SDS = new Button();
            SuspendLayout();
            // 
            // textBoxVarX_SDS
            // 
            textBoxVarX_SDS.Location = new Point(260, 191);
            textBoxVarX_SDS.Name = "textBoxVarX_SDS";
            textBoxVarX_SDS.Size = new Size(100, 23);
            textBoxVarX_SDS.TabIndex = 0;
            textBoxVarX_SDS.Text = "3";
            // 
            // textBoxResult_SDS
            // 
            textBoxResult_SDS.Location = new Point(481, 191);
            textBoxResult_SDS.Name = "textBoxResult_SDS";
            textBoxResult_SDS.ReadOnly = true;
            textBoxResult_SDS.Size = new Size(100, 23);
            textBoxResult_SDS.TabIndex = 1;
            // 
            // buttonDone_SDS
            // 
            buttonDone_SDS.Location = new Point(629, 372);
            buttonDone_SDS.Name = "buttonDone_SDS";
            buttonDone_SDS.Size = new Size(106, 23);
            buttonDone_SDS.TabIndex = 2;
            buttonDone_SDS.Text = "Выполнить";
            buttonDone_SDS.UseVisualStyleBackColor = true;
            // 
            // buttonHelp_SDS
            // 
            buttonHelp_SDS.Location = new Point(553, 372);
            buttonHelp_SDS.Name = "buttonHelp_SDS";
            buttonHelp_SDS.Size = new Size(28, 23);
            buttonHelp_SDS.TabIndex = 3;
            buttonHelp_SDS.Text = "?";
            buttonHelp_SDS.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonHelp_SDS);
            Controls.Add(buttonDone_SDS);
            Controls.Add(textBoxResult_SDS);
            Controls.Add(textBoxVarX_SDS);
            Name = "FormMain";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxVarX_SDS;
        private TextBox textBoxResult_SDS;
        private Button buttonDone_SDS;
        private Button buttonHelp_SDS;
    }
}
