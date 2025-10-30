namespace FootClub
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            System.Windows.Forms.Label matchDateTimeLabel;
            System.Windows.Forms.Label opponentLabel;
            System.Windows.Forms.Label venueLabel;
            System.Windows.Forms.Label resultLabel;
            System.Windows.Forms.Label yellowCardsLabel;
            System.Windows.Forms.Label redCardsLabel;
            this.football_clubDataSet = new FootClub.football_clubDataSet();
            this.matchesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.matchesTableAdapter = new FootClub.football_clubDataSetTableAdapters.MatchesTableAdapter();
            this.tableAdapterManager = new FootClub.football_clubDataSetTableAdapters.TableAdapterManager();
            this.matchesBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.matchesBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.matchesDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.matchDateTimeDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.opponentTextBox = new System.Windows.Forms.TextBox();
            this.venueTextBox = new System.Windows.Forms.TextBox();
            this.resultTextBox = new System.Windows.Forms.TextBox();
            this.yellowCardsTextBox = new System.Windows.Forms.TextBox();
            this.redCardsTextBox = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            matchDateTimeLabel = new System.Windows.Forms.Label();
            opponentLabel = new System.Windows.Forms.Label();
            venueLabel = new System.Windows.Forms.Label();
            resultLabel = new System.Windows.Forms.Label();
            yellowCardsLabel = new System.Windows.Forms.Label();
            redCardsLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.football_clubDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.matchesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.matchesBindingNavigator)).BeginInit();
            this.matchesBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.matchesDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // football_clubDataSet
            // 
            this.football_clubDataSet.DataSetName = "football_clubDataSet";
            this.football_clubDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // matchesBindingSource
            // 
            this.matchesBindingSource.DataMember = "Matches";
            this.matchesBindingSource.DataSource = this.football_clubDataSet;
            // 
            // matchesTableAdapter
            // 
            this.matchesTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.MatchesTableAdapter = this.matchesTableAdapter;
            this.tableAdapterManager.PlayersTableAdapter = null;
            this.tableAdapterManager.TeamsTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = FootClub.football_clubDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // matchesBindingNavigator
            // 
            this.matchesBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.matchesBindingNavigator.BindingSource = this.matchesBindingSource;
            this.matchesBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.matchesBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.matchesBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.matchesBindingNavigatorSaveItem});
            this.matchesBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.matchesBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.matchesBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.matchesBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.matchesBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.matchesBindingNavigator.Name = "matchesBindingNavigator";
            this.matchesBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.matchesBindingNavigator.Size = new System.Drawing.Size(816, 25);
            this.matchesBindingNavigator.TabIndex = 0;
            this.matchesBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Переместить в начало";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Переместить назад";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Положение";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(43, 15);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 6);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 20);
            this.bindingNavigatorMoveNextItem.Text = "Переместить вперед";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 20);
            this.bindingNavigatorMoveLastItem.Text = "Переместить в конец";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 6);
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Добавить";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 20);
            this.bindingNavigatorDeleteItem.Text = "Удалить";
            // 
            // matchesBindingNavigatorSaveItem
            // 
            this.matchesBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.matchesBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("matchesBindingNavigatorSaveItem.Image")));
            this.matchesBindingNavigatorSaveItem.Name = "matchesBindingNavigatorSaveItem";
            this.matchesBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 23);
            this.matchesBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.matchesBindingNavigatorSaveItem.Click += new System.EventHandler(this.matchesBindingNavigatorSaveItem_Click);
            // 
            // matchesDataGridView
            // 
            this.matchesDataGridView.AutoGenerateColumns = false;
            this.matchesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.matchesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7});
            this.matchesDataGridView.DataSource = this.matchesBindingSource;
            this.matchesDataGridView.Location = new System.Drawing.Point(12, 28);
            this.matchesDataGridView.Name = "matchesDataGridView";
            this.matchesDataGridView.Size = new System.Drawing.Size(750, 220);
            this.matchesDataGridView.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Id";
            this.dataGridViewTextBoxColumn1.HeaderText = "Id";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "MatchDateTime";
            this.dataGridViewTextBoxColumn2.HeaderText = "MatchDateTime";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Opponent";
            this.dataGridViewTextBoxColumn3.HeaderText = "Opponent";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Venue";
            this.dataGridViewTextBoxColumn4.HeaderText = "Venue";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Result";
            this.dataGridViewTextBoxColumn5.HeaderText = "Result";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "YellowCards";
            this.dataGridViewTextBoxColumn6.HeaderText = "YellowCards";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "RedCards";
            this.dataGridViewTextBoxColumn7.HeaderText = "RedCards";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // matchDateTimeLabel
            // 
            matchDateTimeLabel.AutoSize = true;
            matchDateTimeLabel.Location = new System.Drawing.Point(25, 276);
            matchDateTimeLabel.Name = "matchDateTimeLabel";
            matchDateTimeLabel.Size = new System.Drawing.Size(92, 13);
            matchDateTimeLabel.TabIndex = 4;
            matchDateTimeLabel.Text = "Match Date Time:";
            // 
            // matchDateTimeDateTimePicker
            // 
            this.matchDateTimeDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.matchesBindingSource, "MatchDateTime", true));
            this.matchDateTimeDateTimePicker.Location = new System.Drawing.Point(123, 272);
            this.matchDateTimeDateTimePicker.Name = "matchDateTimeDateTimePicker";
            this.matchDateTimeDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.matchDateTimeDateTimePicker.TabIndex = 5;
            // 
            // opponentLabel
            // 
            opponentLabel.AutoSize = true;
            opponentLabel.Location = new System.Drawing.Point(25, 301);
            opponentLabel.Name = "opponentLabel";
            opponentLabel.Size = new System.Drawing.Size(57, 13);
            opponentLabel.TabIndex = 6;
            opponentLabel.Text = "Opponent:";
            // 
            // opponentTextBox
            // 
            this.opponentTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.matchesBindingSource, "Opponent", true));
            this.opponentTextBox.Location = new System.Drawing.Point(123, 298);
            this.opponentTextBox.Name = "opponentTextBox";
            this.opponentTextBox.Size = new System.Drawing.Size(200, 20);
            this.opponentTextBox.TabIndex = 7;
            // 
            // venueLabel
            // 
            venueLabel.AutoSize = true;
            venueLabel.Location = new System.Drawing.Point(25, 327);
            venueLabel.Name = "venueLabel";
            venueLabel.Size = new System.Drawing.Size(41, 13);
            venueLabel.TabIndex = 8;
            venueLabel.Text = "Venue:";
            // 
            // venueTextBox
            // 
            this.venueTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.matchesBindingSource, "Venue", true));
            this.venueTextBox.Location = new System.Drawing.Point(123, 324);
            this.venueTextBox.Name = "venueTextBox";
            this.venueTextBox.Size = new System.Drawing.Size(200, 20);
            this.venueTextBox.TabIndex = 9;
            // 
            // resultLabel
            // 
            resultLabel.AutoSize = true;
            resultLabel.Location = new System.Drawing.Point(25, 353);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new System.Drawing.Size(40, 13);
            resultLabel.TabIndex = 10;
            resultLabel.Text = "Result:";
            // 
            // resultTextBox
            // 
            this.resultTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.matchesBindingSource, "Result", true));
            this.resultTextBox.Location = new System.Drawing.Point(123, 350);
            this.resultTextBox.Name = "resultTextBox";
            this.resultTextBox.Size = new System.Drawing.Size(200, 20);
            this.resultTextBox.TabIndex = 11;
            // 
            // yellowCardsLabel
            // 
            yellowCardsLabel.AutoSize = true;
            yellowCardsLabel.Location = new System.Drawing.Point(25, 379);
            yellowCardsLabel.Name = "yellowCardsLabel";
            yellowCardsLabel.Size = new System.Drawing.Size(71, 13);
            yellowCardsLabel.TabIndex = 12;
            yellowCardsLabel.Text = "Yellow Cards:";
            // 
            // yellowCardsTextBox
            // 
            this.yellowCardsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.matchesBindingSource, "YellowCards", true));
            this.yellowCardsTextBox.Location = new System.Drawing.Point(123, 376);
            this.yellowCardsTextBox.Name = "yellowCardsTextBox";
            this.yellowCardsTextBox.Size = new System.Drawing.Size(200, 20);
            this.yellowCardsTextBox.TabIndex = 13;
            // 
            // redCardsLabel
            // 
            redCardsLabel.AutoSize = true;
            redCardsLabel.Location = new System.Drawing.Point(25, 405);
            redCardsLabel.Name = "redCardsLabel";
            redCardsLabel.Size = new System.Drawing.Size(60, 13);
            redCardsLabel.TabIndex = 14;
            redCardsLabel.Text = "Red Cards:";
            // 
            // redCardsTextBox
            // 
            this.redCardsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.matchesBindingSource, "RedCards", true));
            this.redCardsTextBox.Location = new System.Drawing.Point(123, 402);
            this.redCardsTextBox.Name = "redCardsTextBox";
            this.redCardsTextBox.Size = new System.Drawing.Size(200, 20);
            this.redCardsTextBox.TabIndex = 15;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(441, 290);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 16;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(441, 327);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 17;
            this.button2.Text = "Изменить";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(441, 369);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 18;
            this.button3.Text = "Удалить";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(816, 450);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(matchDateTimeLabel);
            this.Controls.Add(this.matchDateTimeDateTimePicker);
            this.Controls.Add(opponentLabel);
            this.Controls.Add(this.opponentTextBox);
            this.Controls.Add(venueLabel);
            this.Controls.Add(this.venueTextBox);
            this.Controls.Add(resultLabel);
            this.Controls.Add(this.resultTextBox);
            this.Controls.Add(yellowCardsLabel);
            this.Controls.Add(this.yellowCardsTextBox);
            this.Controls.Add(redCardsLabel);
            this.Controls.Add(this.redCardsTextBox);
            this.Controls.Add(this.matchesDataGridView);
            this.Controls.Add(this.matchesBindingNavigator);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.football_clubDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.matchesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.matchesBindingNavigator)).EndInit();
            this.matchesBindingNavigator.ResumeLayout(false);
            this.matchesBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.matchesDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private football_clubDataSet football_clubDataSet;
        private System.Windows.Forms.BindingSource matchesBindingSource;
        private football_clubDataSetTableAdapters.MatchesTableAdapter matchesTableAdapter;
        private football_clubDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator matchesBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton matchesBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView matchesDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DateTimePicker matchDateTimeDateTimePicker;
        private System.Windows.Forms.TextBox opponentTextBox;
        private System.Windows.Forms.TextBox venueTextBox;
        private System.Windows.Forms.TextBox resultTextBox;
        private System.Windows.Forms.TextBox yellowCardsTextBox;
        private System.Windows.Forms.TextBox redCardsTextBox;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}