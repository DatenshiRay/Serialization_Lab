namespace FormsApp
{
    partial class PointForm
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
            btnCreate = new Button();
            btnSort = new Button();
            btnSerialize = new Button();
            btnDeserialize = new Button();
            listBox = new ListBox();
            btnClear = new Button();
            SuspendLayout();
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(12, 179);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(75, 23);
            btnCreate.TabIndex = 0;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnSort
            // 
            btnSort.Location = new Point(93, 179);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(75, 23);
            btnSort.TabIndex = 1;
            btnSort.Text = "Sort";
            btnSort.UseVisualStyleBackColor = true;
            btnSort.Click += btnSort_Click;
            // 
            // btnSerialize
            // 
            btnSerialize.Location = new Point(174, 179);
            btnSerialize.Name = "btnSerialize";
            btnSerialize.Size = new Size(75, 23);
            btnSerialize.TabIndex = 2;
            btnSerialize.Text = "Serialize";
            btnSerialize.UseVisualStyleBackColor = true;
            btnSerialize.Click += btnSerialize_Click;
            // 
            // btnDeserialize
            // 
            btnDeserialize.Location = new Point(255, 179);
            btnDeserialize.Name = "btnDeserialize";
            btnDeserialize.Size = new Size(75, 23);
            btnDeserialize.TabIndex = 3;
            btnDeserialize.Text = "Deserialize";
            btnDeserialize.UseVisualStyleBackColor = true;
            btnDeserialize.Click += btnDeserialize_Click;
            // 
            // listBox
            // 
            listBox.FormattingEnabled = true;
            listBox.ItemHeight = 15;
            listBox.Location = new Point(12, 12);
            listBox.Name = "listBox";
            listBox.Size = new Size(318, 154);
            listBox.TabIndex = 4;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(133, 208);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // PointForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 235);
            Controls.Add(btnClear);
            Controls.Add(listBox);
            Controls.Add(btnDeserialize);
            Controls.Add(btnSerialize);
            Controls.Add(btnSort);
            Controls.Add(btnCreate);
            Name = "PointForm";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnCreate;
        private Button btnSort;
        private Button btnSerialize;
        private Button btnDeserialize;
        private ListBox listBox;
        private Button btnClear;
    }
}
