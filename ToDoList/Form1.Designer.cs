namespace ToDoList
{
	partial class Form1
	{
		/// <summary>
		/// 필수 디자이너 변수입니다.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// 사용 중인 모든 리소스를 정리합니다.
		/// </summary>
		/// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form 디자이너에서 생성한 코드

		/// <summary>
		/// 디자이너 지원에 필요한 메서드입니다.
		/// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
		/// </summary>
		private void InitializeComponent()
		{
			this.txtTodo = new System.Windows.Forms.TextBox();
			this.btnAdd = new System.Windows.Forms.Button();
			this.lstTodo = new System.Windows.Forms.CheckedListBox();
			this.btnDeleteSelected = new System.Windows.Forms.Button();
			this.btnDeleteDone = new System.Windows.Forms.Button();
			this.btnClearAll = new System.Windows.Forms.Button();
			this.btnUncheckAll = new System.Windows.Forms.Button();
			this.btnDeleteAll = new System.Windows.Forms.Button();
			this.lblCount = new System.Windows.Forms.Label();
			this.SuspendLayout();
			//
			// txtTodo
			//
			this.txtTodo.Location = new System.Drawing.Point(12, 15);
			this.txtTodo.Name = "txtTodo";
			this.txtTodo.Size = new System.Drawing.Size(410, 25);
			this.txtTodo.TabIndex = 0;
			this.txtTodo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtTodo_KeyDown);
			//
			// btnAdd
			//
			this.btnAdd.Location = new System.Drawing.Point(432, 13);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(136, 30);
			this.btnAdd.TabIndex = 1;
			this.btnAdd.Text = "추가";
			this.btnAdd.UseVisualStyleBackColor = true;
			this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
			//
			// lstTodo
			//
			this.lstTodo.CheckOnClick = true;
			this.lstTodo.FormattingEnabled = true;
			this.lstTodo.Location = new System.Drawing.Point(12, 55);
			this.lstTodo.Name = "lstTodo";
			this.lstTodo.Size = new System.Drawing.Size(410, 340);
			this.lstTodo.TabIndex = 2;
			this.lstTodo.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.LstTodo_ItemCheck);
			//
			// btnDeleteSelected
			//
			this.btnDeleteSelected.Location = new System.Drawing.Point(432, 55);
			this.btnDeleteSelected.Name = "btnDeleteSelected";
			this.btnDeleteSelected.Size = new System.Drawing.Size(136, 40);
			this.btnDeleteSelected.TabIndex = 3;
			this.btnDeleteSelected.Text = "선택 지우기";
			this.btnDeleteSelected.UseVisualStyleBackColor = true;
			this.btnDeleteSelected.Click += new System.EventHandler(this.BtnDeleteSelected_Click);
			//
			// btnDeleteDone
			//
			this.btnDeleteDone.Location = new System.Drawing.Point(432, 105);
			this.btnDeleteDone.Name = "btnDeleteDone";
			this.btnDeleteDone.Size = new System.Drawing.Size(136, 40);
			this.btnDeleteDone.TabIndex = 4;
			this.btnDeleteDone.Text = "완료 지우기";
			this.btnDeleteDone.UseVisualStyleBackColor = true;
			this.btnDeleteDone.Click += new System.EventHandler(this.BtnDeleteDone_Click);
			//
			// btnClearAll
			//
			this.btnClearAll.Location = new System.Drawing.Point(432, 155);
			this.btnClearAll.Name = "btnClearAll";
			this.btnClearAll.Size = new System.Drawing.Size(136, 40);
			this.btnClearAll.TabIndex = 5;
			this.btnClearAll.Text = "전체 지우기";
			this.btnClearAll.UseVisualStyleBackColor = true;
			this.btnClearAll.Click += new System.EventHandler(this.BtnClearAll_Click);
			//
			// btnUncheckAll
			//
			this.btnUncheckAll.Location = new System.Drawing.Point(432, 205);
			this.btnUncheckAll.Name = "btnUncheckAll";
			this.btnUncheckAll.Size = new System.Drawing.Size(136, 40);
			this.btnUncheckAll.TabIndex = 6;
			this.btnUncheckAll.Text = "전체 초기화";
			this.btnUncheckAll.UseVisualStyleBackColor = true;
			this.btnUncheckAll.Click += new System.EventHandler(this.BtnUncheckAll_Click);
			//
			// btnDeleteAll
			//
			this.btnDeleteAll.ForeColor = System.Drawing.Color.Red;
			this.btnDeleteAll.Location = new System.Drawing.Point(432, 255);
			this.btnDeleteAll.Name = "btnDeleteAll";
			this.btnDeleteAll.Size = new System.Drawing.Size(136, 40);
			this.btnDeleteAll.TabIndex = 7;
			this.btnDeleteAll.Text = "전체 삭제";
			this.btnDeleteAll.UseVisualStyleBackColor = true;
			this.btnDeleteAll.Click += new System.EventHandler(this.BtnDeleteAll_Click);
			//
			// lblCount
			//
			this.lblCount.Location = new System.Drawing.Point(12, 405);
			this.lblCount.Name = "lblCount";
			this.lblCount.Size = new System.Drawing.Size(556, 25);
			this.lblCount.TabIndex = 8;
			this.lblCount.Text = "전체 0개 / 완료 0개 / 남음 0개";
			//
			// Form1
			//
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size(580, 440);
			this.Controls.Add(this.lblCount);
			this.Controls.Add(this.btnDeleteAll);
			this.Controls.Add(this.btnUncheckAll);
			this.Controls.Add(this.btnClearAll);
			this.Controls.Add(this.btnDeleteDone);
			this.Controls.Add(this.btnDeleteSelected);
			this.Controls.Add(this.lstTodo);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.txtTodo);
			this.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;
			this.Name = "Form1";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "TODO LIST";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
			this.Load += new System.EventHandler(this.Form1_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox txtTodo;
		private System.Windows.Forms.Button btnAdd;
		private System.Windows.Forms.CheckedListBox lstTodo;
		private System.Windows.Forms.Button btnDeleteSelected;
		private System.Windows.Forms.Button btnDeleteDone;
		private System.Windows.Forms.Button btnClearAll;
		private System.Windows.Forms.Button btnUncheckAll;
		private System.Windows.Forms.Button btnDeleteAll;
		private System.Windows.Forms.Label lblCount;
	}
}
