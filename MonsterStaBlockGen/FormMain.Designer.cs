namespace MonsterStatBlockGen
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            ListViewGroup listViewGroup1 = new ListViewGroup("NPCs", HorizontalAlignment.Left);
            ListViewGroup listViewGroup2 = new ListViewGroup("Monster", HorizontalAlignment.Left);
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            toolStrip = new ToolStrip();
            toolStripButtonNew = new ToolStripButton();
            toolStripButtonOpen = new ToolStripButton();
            toolStripSplitButtonSave = new ToolStripSplitButton();
            saveToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripButtonAddCharacter = new ToolStripButton();
            toolStripButtonRemoveCharacter = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            toolStripButtonGenerate = new ToolStripButton();
            listImages = new ImageList(components);
            listViewCharacters = new ListView();
            columnHeader1 = new ColumnHeader();
            contextMenuList = new ContextMenuStrip(components);
            copyToolStripMenuItem = new ToolStripMenuItem();
            pasteToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuSeperator1 = new ToolStripSeparator();
            removeToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuSeparator2 = new ToolStripSeparator();
            viewToolStripMenuItem = new ToolStripMenuItem();
            tabControlStats = new TabControl();
            tabPageId = new TabPage();
            pictureBoxInfoLanguage = new PictureBox();
            pictureBoxInfoAura = new PictureBox();
            pictureBoxInfoSenses = new PictureBox();
            checkBoxMonster = new CheckBox();
            dataGridViewLanguages = new DataGridView();
            Column4 = new DataGridViewTextBoxColumn();
            columnLanguageSpell = new DataGridViewCheckBoxColumn();
            label14 = new Label();
            dataGridViewAura = new DataGridView();
            columnAuraQuality = new DataGridViewTextBoxColumn();
            columnAuraDescription = new DataGridViewTextBoxColumn();
            columnAuraSpell = new DataGridViewCheckBoxColumn();
            label13 = new Label();
            dataGridViewSenses = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            ColumnSenseSpell = new DataGridViewCheckBoxColumn();
            label12 = new Label();
            upDownSpot = new NumericUpDown();
            label11 = new Label();
            upDownListen = new NumericUpDown();
            label10 = new Label();
            upDownInit = new NumericUpDown();
            label9 = new Label();
            comboBoxSubtype = new ComboBox();
            label8 = new Label();
            comboBoxType = new ComboBox();
            label7 = new Label();
            comboBoxSize = new ComboBox();
            label6 = new Label();
            comboBoxAlignment = new ComboBox();
            label5 = new Label();
            textBoxClass = new TextBox();
            label4 = new Label();
            textBoxRace = new TextBox();
            label3 = new Label();
            textBoxCR = new TextBox();
            label2 = new Label();
            textBoxName = new TextBox();
            label1 = new Label();
            tabPageDefense = new TabPage();
            pictureBoxInfoWeakness = new PictureBox();
            pictureBoxInfoImmune = new PictureBox();
            pictureBoxInfoDamage = new PictureBox();
            pictureBoxInfoDR = new PictureBox();
            pictureBoxInfoAC = new PictureBox();
            label40 = new Label();
            upDownWill = new NumericUpDown();
            label26 = new Label();
            upDownRef = new NumericUpDown();
            label25 = new Label();
            upDownFort = new NumericUpDown();
            label24 = new Label();
            upDownSR = new NumericUpDown();
            upDownHD = new NumericUpDown();
            label19 = new Label();
            upDownHP = new NumericUpDown();
            label18 = new Label();
            dataGridViewWeakness = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            label27 = new Label();
            dataGridViewImmune = new DataGridView();
            Column1 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn2 = new DataGridViewTextBoxColumn();
            label23 = new Label();
            dataGridViewConditionalAC = new DataGridView();
            Column3 = new DataGridViewTextBoxColumn();
            label22 = new Label();
            dataGridViewDamageQualities = new DataGridView();
            columnDamageQuality = new DataGridViewTextBoxColumn();
            label21 = new Label();
            dataGridViewDR = new DataGridView();
            columnDRType = new DataGridViewTextBoxColumn();
            columnDRAmount = new DataGridViewTextBoxColumn();
            label20 = new Label();
            upDownFlatFootAC = new NumericUpDown();
            label17 = new Label();
            upDownTouchAC = new NumericUpDown();
            label16 = new Label();
            upDownAC = new NumericUpDown();
            label15 = new Label();
            tabPageOffense = new TabPage();
            groupSeperator5 = new WindowsSdk.Controls.GroupSeperator();
            textBoxRoutineOption = new TextBox();
            label44 = new Label();
            linkLabelRemoveAttack = new LinkLabel();
            linkLabelAddAttack = new LinkLabel();
            comboBoxAtkRoutine = new ComboBox();
            buttonEditSpeed = new Button();
            pictureBoxInfoSpecialActions = new PictureBox();
            pictureBoxInfoAtkOptions = new PictureBox();
            comboBoxReach = new ComboBox();
            comboBoxSpace = new ComboBox();
            textBoxSpeed = new TextBox();
            dataGridViewSpecialActions = new DataGridView();
            columnSpecialAction = new DataGridViewTextBoxColumn();
            label35 = new Label();
            dataGridViewAttackOptions = new DataGridView();
            columnAtkOptionDescription = new DataGridViewTextBoxColumn();
            label34 = new Label();
            label32 = new Label();
            label33 = new Label();
            upDownGrapple = new NumericUpDown();
            label31 = new Label();
            upDownBaseAttack = new NumericUpDown();
            label30 = new Label();
            dataGridViewAttacks = new DataGridView();
            columnAttackType = new DataGridViewComboBoxColumn();
            columnCombatWeapon = new DataGridViewTextBoxColumn();
            columnCombatDamage = new DataGridViewTextBoxColumn();
            columnCombatCrit = new DataGridViewTextBoxColumn();
            label29 = new Label();
            label28 = new Label();
            tabPageSpells = new TabPage();
            panelSpellClass = new Panel();
            linkLabelImportSpells = new LinkLabel();
            panelDomains = new Panel();
            groupSeperator2 = new WindowsSdk.Controls.GroupSeperator();
            label41 = new Label();
            textBoxDeity = new TextBox();
            dataGridViewDomains = new DataGridView();
            columnDomainName = new DataGridViewTextBoxColumn();
            columnDomainDescription = new DataGridViewTextBoxColumn();
            checkBoxDomains = new CheckBox();
            checkBoxPreparesSpells = new CheckBox();
            upDownSpellFail = new NumericUpDown();
            label42 = new Label();
            dataGridViewSpells = new DataGridView();
            columnSpellName = new DataGridViewTextBoxColumn();
            columnSpellsAtk = new DataGridViewTextBoxColumn();
            columnSpellsDC = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            columnSpellsDomain = new DataGridViewCheckBoxColumn();
            upDownSpellsPerDay = new NumericUpDown();
            labelSpellsPerDay = new Label();
            comboBoxSpellLevel = new ComboBox();
            label39 = new Label();
            groupSeperator1 = new WindowsSdk.Controls.GroupSeperator();
            upDownSpellPen = new NumericUpDown();
            label38 = new Label();
            upDownCasterLevel = new NumericUpDown();
            label37 = new Label();
            panel3 = new Panel();
            groupSeperator4 = new WindowsSdk.Controls.GroupSeperator();
            comboBoxCastingClass = new ComboBox();
            linkLabelRemoveSpellClass = new LinkLabel();
            linkLabelEditSpellClass = new LinkLabel();
            linkLabelAddSpellClass = new LinkLabel();
            label36 = new Label();
            panel2 = new Panel();
            linkLabelRemoveFrequency = new LinkLabel();
            linkLabelEditFrequency = new LinkLabel();
            linkLabelAddFreqency = new LinkLabel();
            comboBoxFrequency = new ComboBox();
            label53 = new Label();
            upDownSACasterLevel = new NumericUpDown();
            label54 = new Label();
            groupSeperator3 = new WindowsSdk.Controls.GroupSeperator();
            dataGridViewSpellLike = new DataGridView();
            columnSpellLikeAbility = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            columnSpellLikeAttack = new DataGridViewTextBoxColumn();
            columnSpellLikeDC = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            tabPageSpellBook = new TabPage();
            dataGridViewSpellbook = new DataGridView();
            columnSpellbookSpell = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            linkLabelImportSpellbook = new LinkLabel();
            label52 = new Label();
            comboBoxSpellbookLevel = new ComboBox();
            tabPageOther = new TabPage();
            linkLabelImportFeats = new LinkLabel();
            linkLabelImportSkills = new LinkLabel();
            pictureBoxInfoSpecialQualities = new PictureBox();
            checkBoxCha = new CheckBox();
            checkBoxWis = new CheckBox();
            checkBoxInt = new CheckBox();
            checkBoxCon = new CheckBox();
            checkBoxDex = new CheckBox();
            checkBoxStr = new CheckBox();
            dataGridViewSkills = new DataGridView();
            ColumnSkill = new DataGridViewTextBoxColumn();
            ColumnSkillMod = new DataGridViewTextBoxColumn();
            label51 = new Label();
            dataGridViewFeats = new DataGridView();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewCheckBoxColumn();
            label50 = new Label();
            dataGridViewSpecialQualities = new DataGridView();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            label49 = new Label();
            upDownCha = new NumericUpDown();
            upDownWis = new NumericUpDown();
            upDownInt = new NumericUpDown();
            upDownCon = new NumericUpDown();
            upDownDex = new NumericUpDown();
            upDownStr = new NumericUpDown();
            tabPagePossessions = new TabPage();
            linkLabelImportPossessions = new LinkLabel();
            dataGridViewPossessions = new DataGridView();
            columnPossessionItem = new DataGridViewTextBoxColumn();
            columnPossessionCombat = new DataGridViewCheckBoxColumn();
            columnPossessionMagic = new DataGridViewCheckBoxColumn();
            tabPageDescription = new TabPage();
            dataGridViewSADefs = new DataGridView();
            Column9 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewComboBoxColumn();
            Column11 = new DataGridViewTextBoxColumn();
            labelNoSelection = new Label();
            toolTip = new ToolTip(components);
            addCharacterToolStripMenuItem = new ToolStripMenuItem();
            toolStrip.SuspendLayout();
            contextMenuList.SuspendLayout();
            tabControlStats.SuspendLayout();
            tabPageId.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoLanguage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoAura).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoSenses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLanguages).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAura).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSenses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownSpot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownListen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownInit).BeginInit();
            tabPageDefense.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoWeakness).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoImmune).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoDamage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoDR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoAC).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownWill).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownRef).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownFort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownSR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownHD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownHP).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWeakness).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewImmune).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewConditionalAC).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDamageQualities).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownFlatFootAC).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownTouchAC).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownAC).BeginInit();
            tabPageOffense.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoSpecialActions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoAtkOptions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSpecialActions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAttackOptions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownGrapple).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownBaseAttack).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAttacks).BeginInit();
            tabPageSpells.SuspendLayout();
            panelSpellClass.SuspendLayout();
            panelDomains.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDomains).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownSpellFail).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSpells).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownSpellsPerDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownSpellPen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownCasterLevel).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)upDownSACasterLevel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSpellLike).BeginInit();
            tabPageSpellBook.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSpellbook).BeginInit();
            panel1.SuspendLayout();
            tabPageOther.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoSpecialQualities).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSkills).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFeats).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSpecialQualities).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownCha).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownWis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownInt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownCon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownDex).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownStr).BeginInit();
            tabPagePossessions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPossessions).BeginInit();
            tabPageDescription.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSADefs).BeginInit();
            SuspendLayout();
            // 
            // toolStrip
            // 
            toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip.Items.AddRange(new ToolStripItem[] { toolStripButtonNew, toolStripButtonOpen, toolStripSplitButtonSave, toolStripSeparator1, toolStripButtonAddCharacter, toolStripButtonRemoveCharacter, toolStripSeparator2, toolStripButtonGenerate });
            toolStrip.Location = new Point(0, 0);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new Size(841, 25);
            toolStrip.TabIndex = 0;
            toolStrip.Text = "toolStrip1";
            // 
            // toolStripButtonNew
            // 
            toolStripButtonNew.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonNew.Image = Properties.Resources.NewFile_16x;
            toolStripButtonNew.ImageTransparentColor = Color.Magenta;
            toolStripButtonNew.Name = "toolStripButtonNew";
            toolStripButtonNew.Size = new Size(23, 22);
            toolStripButtonNew.Text = "New";
            toolStripButtonNew.Click += toolStripButtonNew_Click;
            // 
            // toolStripButtonOpen
            // 
            toolStripButtonOpen.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonOpen.Image = Properties.Resources.OpenFolder_16x;
            toolStripButtonOpen.ImageTransparentColor = Color.Magenta;
            toolStripButtonOpen.Name = "toolStripButtonOpen";
            toolStripButtonOpen.Size = new Size(23, 22);
            toolStripButtonOpen.Text = "Open";
            toolStripButtonOpen.Click += toolStripButtonOpen_Click;
            // 
            // toolStripSplitButtonSave
            // 
            toolStripSplitButtonSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripSplitButtonSave.DropDownItems.AddRange(new ToolStripItem[] { saveToolStripMenuItem, saveAsToolStripMenuItem });
            toolStripSplitButtonSave.Image = Properties.Resources.Save_16x;
            toolStripSplitButtonSave.ImageTransparentColor = Color.Magenta;
            toolStripSplitButtonSave.Name = "toolStripSplitButtonSave";
            toolStripSplitButtonSave.Size = new Size(32, 22);
            toolStripSplitButtonSave.Text = "Save";
            toolStripSplitButtonSave.ButtonClick += toolStripSplitButtonSave_ButtonClick;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            saveToolStripMenuItem.Image = Properties.Resources.Save_16x;
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveToolStripMenuItem.Size = new Size(143, 22);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Image = Properties.Resources.SaveAs_16x;
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.Size = new Size(143, 22);
            saveAsToolStripMenuItem.Text = "Save As";
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
            // 
            // toolStripButtonAddCharacter
            // 
            toolStripButtonAddCharacter.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonAddCharacter.Image = (Image)resources.GetObject("toolStripButtonAddCharacter.Image");
            toolStripButtonAddCharacter.ImageTransparentColor = Color.Magenta;
            toolStripButtonAddCharacter.Name = "toolStripButtonAddCharacter";
            toolStripButtonAddCharacter.Size = new Size(23, 22);
            toolStripButtonAddCharacter.Text = "Add Character";
            toolStripButtonAddCharacter.Click += toolStripButtonAddCharacter_Click;
            // 
            // toolStripButtonRemoveCharacter
            // 
            toolStripButtonRemoveCharacter.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonRemoveCharacter.Image = (Image)resources.GetObject("toolStripButtonRemoveCharacter.Image");
            toolStripButtonRemoveCharacter.ImageTransparentColor = Color.Magenta;
            toolStripButtonRemoveCharacter.Name = "toolStripButtonRemoveCharacter";
            toolStripButtonRemoveCharacter.Size = new Size(23, 22);
            toolStripButtonRemoveCharacter.Text = "Remove character";
            toolStripButtonRemoveCharacter.Click += toolStripButtonRemoveCharacter_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 25);
            // 
            // toolStripButtonGenerate
            // 
            toolStripButtonGenerate.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonGenerate.Image = (Image)resources.GetObject("toolStripButtonGenerate.Image");
            toolStripButtonGenerate.ImageTransparentColor = Color.Magenta;
            toolStripButtonGenerate.Name = "toolStripButtonGenerate";
            toolStripButtonGenerate.Size = new Size(23, 22);
            toolStripButtonGenerate.Text = "Generate stat blocks";
            toolStripButtonGenerate.Click += toolStripButtonGenerate_Click;
            // 
            // listImages
            // 
            listImages.ColorDepth = ColorDepth.Depth32Bit;
            listImages.ImageStream = (ImageListStreamer)resources.GetObject("listImages.ImageStream");
            listImages.TransparentColor = Color.Transparent;
            listImages.Images.SetKeyName(0, "Monster");
            listImages.Images.SetKeyName(1, "NPC");
            // 
            // listViewCharacters
            // 
            listViewCharacters.Columns.AddRange(new ColumnHeader[] { columnHeader1 });
            listViewCharacters.ContextMenuStrip = contextMenuList;
            listViewCharacters.Dock = DockStyle.Left;
            listViewGroup1.Header = "NPCs";
            listViewGroup1.Name = "listViewGroupNpc";
            listViewGroup2.Header = "Monster";
            listViewGroup2.Name = "listViewGroupMonster";
            listViewCharacters.Groups.AddRange(new ListViewGroup[] { listViewGroup1, listViewGroup2 });
            listViewCharacters.HeaderStyle = ColumnHeaderStyle.None;
            listViewCharacters.Location = new Point(0, 25);
            listViewCharacters.MultiSelect = false;
            listViewCharacters.Name = "listViewCharacters";
            listViewCharacters.Size = new Size(240, 753);
            listViewCharacters.SmallImageList = listImages;
            listViewCharacters.Sorting = SortOrder.Ascending;
            listViewCharacters.TabIndex = 1;
            listViewCharacters.UseCompatibleStateImageBehavior = false;
            listViewCharacters.View = View.Details;
            listViewCharacters.SelectedIndexChanged += listViewCharacters_SelectedIndexChanged;
            listViewCharacters.DoubleClick += listViewCharacters_DoubleClick;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Name";
            columnHeader1.Width = 200;
            // 
            // contextMenuList
            // 
            contextMenuList.Items.AddRange(new ToolStripItem[] { copyToolStripMenuItem, pasteToolStripMenuItem, toolStripMenuSeperator1, addCharacterToolStripMenuItem, removeToolStripMenuItem, toolStripMenuSeparator2, viewToolStripMenuItem });
            contextMenuList.Name = "contextMenuStrip1";
            contextMenuList.Size = new Size(194, 148);
            contextMenuList.Opening += contextMenuList_Opening;
            // 
            // copyToolStripMenuItem
            // 
            copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            copyToolStripMenuItem.Size = new Size(193, 22);
            copyToolStripMenuItem.Text = "Copy";
            copyToolStripMenuItem.Click += copyToolStripMenuItem_Click;
            // 
            // pasteToolStripMenuItem
            // 
            pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            pasteToolStripMenuItem.Size = new Size(193, 22);
            pasteToolStripMenuItem.Text = "Paste";
            pasteToolStripMenuItem.Click += pasteToolStripMenuItem_Click;
            // 
            // toolStripMenuSeperator1
            // 
            toolStripMenuSeperator1.Name = "toolStripMenuSeperator1";
            toolStripMenuSeperator1.Size = new Size(190, 6);
            // 
            // removeToolStripMenuItem
            // 
            removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            removeToolStripMenuItem.Size = new Size(193, 22);
            removeToolStripMenuItem.Text = "Remove";
            removeToolStripMenuItem.Click += removeToolStripMenuItem_Click;
            // 
            // toolStripMenuSeparator2
            // 
            toolStripMenuSeparator2.Name = "toolStripMenuSeparator2";
            toolStripMenuSeparator2.Size = new Size(190, 6);
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(193, 22);
            viewToolStripMenuItem.Text = "Generate stat block...";
            viewToolStripMenuItem.Click += viewToolStripMenuItem_Click;
            // 
            // tabControlStats
            // 
            tabControlStats.Controls.Add(tabPageId);
            tabControlStats.Controls.Add(tabPageDefense);
            tabControlStats.Controls.Add(tabPageOffense);
            tabControlStats.Controls.Add(tabPageSpells);
            tabControlStats.Controls.Add(tabPageSpellBook);
            tabControlStats.Controls.Add(tabPageOther);
            tabControlStats.Controls.Add(tabPagePossessions);
            tabControlStats.Controls.Add(tabPageDescription);
            tabControlStats.Dock = DockStyle.Fill;
            tabControlStats.Location = new Point(240, 25);
            tabControlStats.Name = "tabControlStats";
            tabControlStats.SelectedIndex = 0;
            tabControlStats.Size = new Size(601, 753);
            tabControlStats.TabIndex = 0;
            tabControlStats.Visible = false;
            // 
            // tabPageId
            // 
            tabPageId.Controls.Add(pictureBoxInfoLanguage);
            tabPageId.Controls.Add(pictureBoxInfoAura);
            tabPageId.Controls.Add(pictureBoxInfoSenses);
            tabPageId.Controls.Add(checkBoxMonster);
            tabPageId.Controls.Add(dataGridViewLanguages);
            tabPageId.Controls.Add(label14);
            tabPageId.Controls.Add(dataGridViewAura);
            tabPageId.Controls.Add(label13);
            tabPageId.Controls.Add(dataGridViewSenses);
            tabPageId.Controls.Add(label12);
            tabPageId.Controls.Add(upDownSpot);
            tabPageId.Controls.Add(label11);
            tabPageId.Controls.Add(upDownListen);
            tabPageId.Controls.Add(label10);
            tabPageId.Controls.Add(upDownInit);
            tabPageId.Controls.Add(label9);
            tabPageId.Controls.Add(comboBoxSubtype);
            tabPageId.Controls.Add(label8);
            tabPageId.Controls.Add(comboBoxType);
            tabPageId.Controls.Add(label7);
            tabPageId.Controls.Add(comboBoxSize);
            tabPageId.Controls.Add(label6);
            tabPageId.Controls.Add(comboBoxAlignment);
            tabPageId.Controls.Add(label5);
            tabPageId.Controls.Add(textBoxClass);
            tabPageId.Controls.Add(label4);
            tabPageId.Controls.Add(textBoxRace);
            tabPageId.Controls.Add(label3);
            tabPageId.Controls.Add(textBoxCR);
            tabPageId.Controls.Add(label2);
            tabPageId.Controls.Add(textBoxName);
            tabPageId.Controls.Add(label1);
            tabPageId.Location = new Point(4, 24);
            tabPageId.Name = "tabPageId";
            tabPageId.Padding = new Padding(3);
            tabPageId.Size = new Size(593, 725);
            tabPageId.TabIndex = 0;
            tabPageId.Text = "Encounter";
            tabPageId.UseVisualStyleBackColor = true;
            // 
            // pictureBoxInfoLanguage
            // 
            pictureBoxInfoLanguage.Image = Properties.Resources.Help;
            pictureBoxInfoLanguage.Location = new Point(79, 525);
            pictureBoxInfoLanguage.Name = "pictureBoxInfoLanguage";
            pictureBoxInfoLanguage.Size = new Size(16, 16);
            pictureBoxInfoLanguage.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxInfoLanguage.TabIndex = 31;
            pictureBoxInfoLanguage.TabStop = false;
            // 
            // pictureBoxInfoAura
            // 
            pictureBoxInfoAura.Image = Properties.Resources.Help;
            pictureBoxInfoAura.Location = new Point(47, 401);
            pictureBoxInfoAura.Name = "pictureBoxInfoAura";
            pictureBoxInfoAura.Size = new Size(16, 16);
            pictureBoxInfoAura.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxInfoAura.TabIndex = 30;
            pictureBoxInfoAura.TabStop = false;
            // 
            // pictureBoxInfoSenses
            // 
            pictureBoxInfoSenses.Image = Properties.Resources.Help;
            pictureBoxInfoSenses.Location = new Point(57, 257);
            pictureBoxInfoSenses.Name = "pictureBoxInfoSenses";
            pictureBoxInfoSenses.Size = new Size(16, 16);
            pictureBoxInfoSenses.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxInfoSenses.TabIndex = 29;
            pictureBoxInfoSenses.TabStop = false;
            // 
            // checkBoxMonster
            // 
            checkBoxMonster.AutoSize = true;
            checkBoxMonster.Location = new Point(379, 29);
            checkBoxMonster.Name = "checkBoxMonster";
            checkBoxMonster.Size = new Size(70, 19);
            checkBoxMonster.TabIndex = 4;
            checkBoxMonster.Text = "Monster";
            checkBoxMonster.UseVisualStyleBackColor = true;
            checkBoxMonster.CheckedChanged += checkBoxMonster_CheckedChanged;
            // 
            // dataGridViewLanguages
            // 
            dataGridViewLanguages.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLanguages.Columns.AddRange(new DataGridViewColumn[] { Column4, columnLanguageSpell });
            dataGridViewLanguages.Location = new Point(6, 543);
            dataGridViewLanguages.Name = "dataGridViewLanguages";
            dataGridViewLanguages.Size = new Size(581, 133);
            dataGridViewLanguages.TabIndex = 28;
            dataGridViewLanguages.EditingControlShowing += dataGridViewLanguages_EditingControlShowing;
            dataGridViewLanguages.RowValidated += dataGridViewLanguages_RowValidated;
            dataGridViewLanguages.UserAddedRow += dataGridViewLanguages_UserAddedRow;
            dataGridViewLanguages.UserDeletingRow += dataGridViewLanguages_UserDeletingRow_1;
            // 
            // Column4
            // 
            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column4.HeaderText = "Language/Ability";
            Column4.Name = "Column4";
            // 
            // columnLanguageSpell
            // 
            columnLanguageSpell.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnLanguageSpell.HeaderText = "Spell";
            columnLanguageSpell.Name = "columnLanguageSpell";
            columnLanguageSpell.Width = 38;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(6, 525);
            label14.Name = "label14";
            label14.Size = new Size(67, 15);
            label14.TabIndex = 27;
            label14.Text = "Languages:";
            // 
            // dataGridViewAura
            // 
            dataGridViewAura.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAura.Columns.AddRange(new DataGridViewColumn[] { columnAuraQuality, columnAuraDescription, columnAuraSpell });
            dataGridViewAura.Location = new Point(6, 419);
            dataGridViewAura.Name = "dataGridViewAura";
            dataGridViewAura.Size = new Size(581, 89);
            dataGridViewAura.TabIndex = 26;
            dataGridViewAura.RowValidated += dataGridViewAura_RowValidated;
            dataGridViewAura.UserAddedRow += dataGridViewAura_UserAddedRow;
            dataGridViewAura.UserDeletingRow += dataGridViewAura_UserDeletingRow_1;
            // 
            // columnAuraQuality
            // 
            columnAuraQuality.HeaderText = "Quality";
            columnAuraQuality.Name = "columnAuraQuality";
            columnAuraQuality.Resizable = DataGridViewTriState.True;
            columnAuraQuality.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnAuraDescription
            // 
            columnAuraDescription.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnAuraDescription.HeaderText = "Description";
            columnAuraDescription.Name = "columnAuraDescription";
            // 
            // columnAuraSpell
            // 
            columnAuraSpell.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnAuraSpell.HeaderText = "Spell";
            columnAuraSpell.Name = "columnAuraSpell";
            columnAuraSpell.Width = 38;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(6, 401);
            label13.Name = "label13";
            label13.Size = new Size(35, 15);
            label13.TabIndex = 25;
            label13.Text = "Aura:";
            // 
            // dataGridViewSenses
            // 
            dataGridViewSenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSenses.Columns.AddRange(new DataGridViewColumn[] { Column2, ColumnSenseSpell });
            dataGridViewSenses.Location = new Point(6, 275);
            dataGridViewSenses.Name = "dataGridViewSenses";
            dataGridViewSenses.Size = new Size(581, 113);
            dataGridViewSenses.TabIndex = 24;
            dataGridViewSenses.RowValidating += dataGridViewSenses_RowValidating;
            dataGridViewSenses.UserAddedRow += dataGridViewSenses_UserAddedRow;
            dataGridViewSenses.UserDeletingRow += dataGridViewSenses_UserDeletingRow_1;
            // 
            // Column2
            // 
            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.HeaderText = "Quality";
            Column2.Name = "Column2";
            // 
            // ColumnSenseSpell
            // 
            ColumnSenseSpell.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnSenseSpell.HeaderText = "Spell";
            ColumnSenseSpell.Name = "ColumnSenseSpell";
            ColumnSenseSpell.Width = 38;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 257);
            label12.Name = "label12";
            label12.Size = new Size(45, 15);
            label12.TabIndex = 23;
            label12.Text = "Senses:";
            // 
            // upDownSpot
            // 
            upDownSpot.Location = new Point(145, 207);
            upDownSpot.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            upDownSpot.Minimum = new decimal(new int[] { 50, 0, 0, int.MinValue });
            upDownSpot.Name = "upDownSpot";
            upDownSpot.Size = new Size(47, 23);
            upDownSpot.TabIndex = 22;
            upDownSpot.ValueChanged += upDownSpot_ValueChanged;
            upDownSpot.Enter += upDown_Enter;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(145, 189);
            label11.Name = "label11";
            label11.Size = new Size(34, 15);
            label11.TabIndex = 21;
            label11.Text = "Spot:";
            // 
            // upDownListen
            // 
            upDownListen.Location = new Point(91, 207);
            upDownListen.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            upDownListen.Minimum = new decimal(new int[] { 50, 0, 0, int.MinValue });
            upDownListen.Name = "upDownListen";
            upDownListen.Size = new Size(47, 23);
            upDownListen.TabIndex = 20;
            upDownListen.ValueChanged += upDownListen_ValueChanged;
            upDownListen.Enter += upDown_Enter;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(91, 189);
            label10.Name = "label10";
            label10.Size = new Size(41, 15);
            label10.TabIndex = 19;
            label10.Text = "Listen:";
            // 
            // upDownInit
            // 
            upDownInit.Location = new Point(10, 207);
            upDownInit.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            upDownInit.Minimum = new decimal(new int[] { 50, 0, 0, int.MinValue });
            upDownInit.Name = "upDownInit";
            upDownInit.Size = new Size(47, 23);
            upDownInit.TabIndex = 18;
            upDownInit.ValueChanged += upDownInit_ValueChanged;
            upDownInit.Enter += upDown_Enter;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(10, 189);
            label9.Name = "label9";
            label9.Size = new Size(27, 15);
            label9.TabIndex = 17;
            label9.Text = "Init:";
            // 
            // comboBoxSubtype
            // 
            comboBoxSubtype.FormattingEnabled = true;
            comboBoxSubtype.Location = new Point(375, 146);
            comboBoxSubtype.Name = "comboBoxSubtype";
            comboBoxSubtype.Size = new Size(144, 23);
            comboBoxSubtype.TabIndex = 16;
            comboBoxSubtype.TextChanged += comboBoxSubtype_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(375, 128);
            label8.Name = "label8";
            label8.Size = new Size(53, 15);
            label8.TabIndex = 15;
            label8.Text = "Subtype:";
            // 
            // comboBoxType
            // 
            comboBoxType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Location = new Point(217, 146);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(152, 23);
            comboBoxType.TabIndex = 14;
            comboBoxType.SelectedIndexChanged += comboBoxType_SelectedIndexChanged;
            comboBoxType.TextChanged += comboBoxType_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(217, 128);
            label7.Name = "label7";
            label7.Size = new Size(35, 15);
            label7.TabIndex = 13;
            label7.Text = "Type:";
            // 
            // comboBoxSize
            // 
            comboBoxSize.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSize.FormattingEnabled = true;
            comboBoxSize.Location = new Point(87, 146);
            comboBoxSize.Name = "comboBoxSize";
            comboBoxSize.Size = new Size(115, 23);
            comboBoxSize.TabIndex = 12;
            comboBoxSize.SelectedIndexChanged += comboBoxSize_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(87, 128);
            label6.Name = "label6";
            label6.Size = new Size(30, 15);
            label6.TabIndex = 11;
            label6.Text = "Size:";
            // 
            // comboBoxAlignment
            // 
            comboBoxAlignment.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxAlignment.FormattingEnabled = true;
            comboBoxAlignment.Location = new Point(6, 146);
            comboBoxAlignment.Name = "comboBoxAlignment";
            comboBoxAlignment.Size = new Size(66, 23);
            comboBoxAlignment.TabIndex = 10;
            comboBoxAlignment.SelectedIndexChanged += comboBoxAlignment_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 128);
            label5.Name = "label5";
            label5.Size = new Size(66, 15);
            label5.TabIndex = 9;
            label5.Text = "Alignment:";
            // 
            // textBoxClass
            // 
            textBoxClass.Location = new Point(182, 85);
            textBoxClass.Name = "textBoxClass";
            textBoxClass.Size = new Size(341, 23);
            textBoxClass.TabIndex = 8;
            textBoxClass.TextChanged += textBoxClass_TextChanged;
            textBoxClass.Enter += textBox_Enter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(182, 67);
            label4.Name = "label4";
            label4.Size = new Size(66, 15);
            label4.TabIndex = 7;
            label4.Text = "Class/level:";
            // 
            // textBoxRace
            // 
            textBoxRace.Location = new Point(6, 85);
            textBoxRace.Name = "textBoxRace";
            textBoxRace.Size = new Size(160, 23);
            textBoxRace.TabIndex = 6;
            textBoxRace.TextChanged += textBoxRace_TextChanged;
            textBoxRace.Enter += textBox_Enter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 67);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 5;
            label3.Text = "Race:";
            // 
            // textBoxCR
            // 
            textBoxCR.Location = new Point(295, 29);
            textBoxCR.Name = "textBoxCR";
            textBoxCR.Size = new Size(62, 23);
            textBoxCR.TabIndex = 3;
            textBoxCR.TextChanged += textBoxCR_TextChanged;
            textBoxCR.Enter += textBox_Enter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(295, 11);
            label2.Name = "label2";
            label2.Size = new Size(25, 15);
            label2.TabIndex = 2;
            label2.Text = "CR:";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(6, 29);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(274, 23);
            textBoxName.TabIndex = 1;
            textBoxName.Enter += textBox_Enter;
            textBoxName.Validated += textBoxName_Validated;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 11);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 0;
            label1.Text = "Name:";
            // 
            // tabPageDefense
            // 
            tabPageDefense.Controls.Add(pictureBoxInfoWeakness);
            tabPageDefense.Controls.Add(pictureBoxInfoImmune);
            tabPageDefense.Controls.Add(pictureBoxInfoDamage);
            tabPageDefense.Controls.Add(pictureBoxInfoDR);
            tabPageDefense.Controls.Add(pictureBoxInfoAC);
            tabPageDefense.Controls.Add(label40);
            tabPageDefense.Controls.Add(upDownWill);
            tabPageDefense.Controls.Add(label26);
            tabPageDefense.Controls.Add(upDownRef);
            tabPageDefense.Controls.Add(label25);
            tabPageDefense.Controls.Add(upDownFort);
            tabPageDefense.Controls.Add(label24);
            tabPageDefense.Controls.Add(upDownSR);
            tabPageDefense.Controls.Add(upDownHD);
            tabPageDefense.Controls.Add(label19);
            tabPageDefense.Controls.Add(upDownHP);
            tabPageDefense.Controls.Add(label18);
            tabPageDefense.Controls.Add(dataGridViewWeakness);
            tabPageDefense.Controls.Add(label27);
            tabPageDefense.Controls.Add(dataGridViewImmune);
            tabPageDefense.Controls.Add(label23);
            tabPageDefense.Controls.Add(dataGridViewConditionalAC);
            tabPageDefense.Controls.Add(label22);
            tabPageDefense.Controls.Add(dataGridViewDamageQualities);
            tabPageDefense.Controls.Add(label21);
            tabPageDefense.Controls.Add(dataGridViewDR);
            tabPageDefense.Controls.Add(label20);
            tabPageDefense.Controls.Add(upDownFlatFootAC);
            tabPageDefense.Controls.Add(label17);
            tabPageDefense.Controls.Add(upDownTouchAC);
            tabPageDefense.Controls.Add(label16);
            tabPageDefense.Controls.Add(upDownAC);
            tabPageDefense.Controls.Add(label15);
            tabPageDefense.Location = new Point(4, 24);
            tabPageDefense.Name = "tabPageDefense";
            tabPageDefense.Padding = new Padding(3);
            tabPageDefense.Size = new Size(593, 725);
            tabPageDefense.TabIndex = 1;
            tabPageDefense.Text = "Defense";
            tabPageDefense.UseVisualStyleBackColor = true;
            // 
            // pictureBoxInfoWeakness
            // 
            pictureBoxInfoWeakness.Image = Properties.Resources.Help;
            pictureBoxInfoWeakness.Location = new Point(74, 613);
            pictureBoxInfoWeakness.Name = "pictureBoxInfoWeakness";
            pictureBoxInfoWeakness.Size = new Size(16, 16);
            pictureBoxInfoWeakness.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxInfoWeakness.TabIndex = 34;
            pictureBoxInfoWeakness.TabStop = false;
            // 
            // pictureBoxInfoImmune
            // 
            pictureBoxInfoImmune.Image = Properties.Resources.Help;
            pictureBoxInfoImmune.Location = new Point(147, 488);
            pictureBoxInfoImmune.Name = "pictureBoxInfoImmune";
            pictureBoxInfoImmune.Size = new Size(16, 16);
            pictureBoxInfoImmune.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxInfoImmune.TabIndex = 33;
            pictureBoxInfoImmune.TabStop = false;
            // 
            // pictureBoxInfoDamage
            // 
            pictureBoxInfoDamage.Image = Properties.Resources.Help;
            pictureBoxInfoDamage.Location = new Point(155, 369);
            pictureBoxInfoDamage.Name = "pictureBoxInfoDamage";
            pictureBoxInfoDamage.Size = new Size(16, 16);
            pictureBoxInfoDamage.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxInfoDamage.TabIndex = 32;
            pictureBoxInfoDamage.TabStop = false;
            // 
            // pictureBoxInfoDR
            // 
            pictureBoxInfoDR.Image = Properties.Resources.Help;
            pictureBoxInfoDR.Location = new Point(120, 250);
            pictureBoxInfoDR.Name = "pictureBoxInfoDR";
            pictureBoxInfoDR.Size = new Size(16, 16);
            pictureBoxInfoDR.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxInfoDR.TabIndex = 31;
            pictureBoxInfoDR.TabStop = false;
            // 
            // pictureBoxInfoAC
            // 
            pictureBoxInfoAC.Image = Properties.Resources.Help;
            pictureBoxInfoAC.Location = new Point(156, 131);
            pictureBoxInfoAC.Name = "pictureBoxInfoAC";
            pictureBoxInfoAC.Size = new Size(16, 16);
            pictureBoxInfoAC.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxInfoAC.TabIndex = 30;
            pictureBoxInfoAC.TabStop = false;
            // 
            // label40
            // 
            label40.AutoSize = true;
            label40.Location = new Point(6, 77);
            label40.Name = "label40";
            label40.Size = new Size(23, 15);
            label40.TabIndex = 28;
            label40.Text = "SR:";
            // 
            // upDownWill
            // 
            upDownWill.Location = new Point(237, 95);
            upDownWill.Minimum = new decimal(new int[] { 20, 0, 0, int.MinValue });
            upDownWill.Name = "upDownWill";
            upDownWill.Size = new Size(54, 23);
            upDownWill.TabIndex = 17;
            upDownWill.ValueChanged += upDownWill_ValueChanged;
            upDownWill.Enter += upDown_Enter;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(237, 77);
            label26.Name = "label26";
            label26.Size = new Size(30, 15);
            label26.TabIndex = 16;
            label26.Text = "Will:";
            // 
            // upDownRef
            // 
            upDownRef.Location = new Point(177, 95);
            upDownRef.Minimum = new decimal(new int[] { 20, 0, 0, int.MinValue });
            upDownRef.Name = "upDownRef";
            upDownRef.Size = new Size(54, 23);
            upDownRef.TabIndex = 15;
            upDownRef.ValueChanged += upDownRef_ValueChanged;
            upDownRef.Enter += upDown_Enter;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(177, 77);
            label25.Name = "label25";
            label25.Size = new Size(27, 15);
            label25.TabIndex = 14;
            label25.Text = "Ref:";
            // 
            // upDownFort
            // 
            upDownFort.Location = new Point(117, 95);
            upDownFort.Minimum = new decimal(new int[] { 20, 0, 0, int.MinValue });
            upDownFort.Name = "upDownFort";
            upDownFort.Size = new Size(54, 23);
            upDownFort.TabIndex = 13;
            upDownFort.ValueChanged += upDownFort_ValueChanged;
            upDownFort.Enter += upDown_Enter;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(117, 77);
            label24.Name = "label24";
            label24.Size = new Size(31, 15);
            label24.TabIndex = 12;
            label24.Text = "Fort:";
            // 
            // upDownSR
            // 
            upDownSR.Location = new Point(6, 95);
            upDownSR.Name = "upDownSR";
            upDownSR.Size = new Size(51, 23);
            upDownSR.TabIndex = 11;
            upDownSR.ValueChanged += upDownSR_ValueChanged;
            upDownSR.Enter += upDown_Enter;
            // 
            // upDownHD
            // 
            upDownHD.Location = new Point(386, 32);
            upDownHD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            upDownHD.Name = "upDownHD";
            upDownHD.Size = new Size(59, 23);
            upDownHD.TabIndex = 9;
            upDownHD.Value = new decimal(new int[] { 1, 0, 0, 0 });
            upDownHD.ValueChanged += upDownHD_ValueChanged;
            upDownHD.Enter += upDown_Enter;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(386, 14);
            label19.Name = "label19";
            label19.Size = new Size(27, 15);
            label19.TabIndex = 8;
            label19.Text = "HD:";
            // 
            // upDownHP
            // 
            upDownHP.Location = new Point(311, 32);
            upDownHP.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            upDownHP.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            upDownHP.Name = "upDownHP";
            upDownHP.Size = new Size(69, 23);
            upDownHP.TabIndex = 7;
            upDownHP.Value = new decimal(new int[] { 1, 0, 0, 0 });
            upDownHP.ValueChanged += upDownHP_ValueChanged;
            upDownHP.Enter += upDown_Enter;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(311, 14);
            label18.Name = "label18";
            label18.Size = new Size(26, 15);
            label18.TabIndex = 6;
            label18.Text = "HP:";
            // 
            // dataGridViewWeakness
            // 
            dataGridViewWeakness.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewWeakness.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1 });
            dataGridViewWeakness.Location = new Point(6, 632);
            dataGridViewWeakness.Name = "dataGridViewWeakness";
            dataGridViewWeakness.Size = new Size(581, 85);
            dataGridViewWeakness.TabIndex = 27;
            dataGridViewWeakness.RowValidated += dataGridViewWeakness_RowValidated;
            dataGridViewWeakness.UserAddedRow += dataGridViewWeakness_UserAddedRow;
            dataGridViewWeakness.UserDeletingRow += dataGridViewWeakness_UserDeletingRow;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn1.HeaderText = "Weakness";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.Resizable = DataGridViewTriState.True;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new Point(6, 614);
            label27.Name = "label27";
            label27.Size = new Size(62, 15);
            label27.TabIndex = 26;
            label27.Text = "Weakness:";
            // 
            // dataGridViewImmune
            // 
            dataGridViewImmune.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewImmune.Columns.AddRange(new DataGridViewColumn[] { Column1, dataGridViewComboBoxColumn2 });
            dataGridViewImmune.Location = new Point(6, 507);
            dataGridViewImmune.Name = "dataGridViewImmune";
            dataGridViewImmune.Size = new Size(581, 85);
            dataGridViewImmune.TabIndex = 25;
            dataGridViewImmune.RowValidating += dataGridViewImmune_RowValidating;
            dataGridViewImmune.UserAddedRow += dataGridViewImmune_UserAddedRow;
            dataGridViewImmune.UserDeletingRow += dataGridViewImmune_UserDeletingRow;
            // 
            // Column1
            // 
            Column1.HeaderText = "Type";
            Column1.Items.AddRange(new object[] { "Immunity", "Resistance" });
            Column1.Name = "Column1";
            Column1.Width = 150;
            // 
            // dataGridViewComboBoxColumn2
            // 
            dataGridViewComboBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewComboBoxColumn2.HeaderText = "Quality";
            dataGridViewComboBoxColumn2.Name = "dataGridViewComboBoxColumn2";
            dataGridViewComboBoxColumn2.Resizable = DataGridViewTriState.True;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(6, 489);
            label23.Name = "label23";
            label23.Size = new Size(135, 15);
            label23.TabIndex = 24;
            label23.Text = "Immunities/Resistances:";
            // 
            // dataGridViewConditionalAC
            // 
            dataGridViewConditionalAC.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewConditionalAC.Columns.AddRange(new DataGridViewColumn[] { Column3 });
            dataGridViewConditionalAC.Location = new Point(6, 150);
            dataGridViewConditionalAC.Name = "dataGridViewConditionalAC";
            dataGridViewConditionalAC.Size = new Size(581, 85);
            dataGridViewConditionalAC.TabIndex = 19;
            dataGridViewConditionalAC.EditingControlShowing += dataGridViewConditionalAC_EditingControlShowing;
            dataGridViewConditionalAC.RowValidated += dataGridViewConditionalAC_RowValidated;
            dataGridViewConditionalAC.UserAddedRow += dataGridViewConditionalAC_UserAddedRow;
            dataGridViewConditionalAC.UserDeletingRow += dataGridViewConditionalAC_UserDeletingRow;
            // 
            // Column3
            // 
            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.HeaderText = "Modifer";
            Column3.Name = "Column3";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(6, 132);
            label22.Name = "label22";
            label22.Size = new Size(144, 15);
            label22.TabIndex = 18;
            label22.Text = "Conditional AC modifiers:";
            // 
            // dataGridViewDamageQualities
            // 
            dataGridViewDamageQualities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDamageQualities.Columns.AddRange(new DataGridViewColumn[] { columnDamageQuality });
            dataGridViewDamageQualities.Location = new Point(6, 388);
            dataGridViewDamageQualities.Name = "dataGridViewDamageQualities";
            dataGridViewDamageQualities.Size = new Size(581, 85);
            dataGridViewDamageQualities.TabIndex = 23;
            dataGridViewDamageQualities.RowValidated += dataGridViewDamageQualities_RowValidated;
            dataGridViewDamageQualities.UserAddedRow += dataGridViewDamageQualities_UserAddedRow;
            dataGridViewDamageQualities.UserDeletingRow += dataGridViewDamageQualities_UserDeletingRow;
            // 
            // columnDamageQuality
            // 
            columnDamageQuality.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnDamageQuality.HeaderText = "Quality";
            columnDamageQuality.Name = "columnDamageQuality";
            columnDamageQuality.Resizable = DataGridViewTriState.True;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(6, 370);
            label21.Name = "label21";
            label21.Size = new Size(145, 15);
            label21.TabIndex = 22;
            label21.Text = "Damage/healing qualities:";
            // 
            // dataGridViewDR
            // 
            dataGridViewDR.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDR.Columns.AddRange(new DataGridViewColumn[] { columnDRType, columnDRAmount });
            dataGridViewDR.Location = new Point(6, 269);
            dataGridViewDR.Name = "dataGridViewDR";
            dataGridViewDR.Size = new Size(581, 85);
            dataGridViewDR.TabIndex = 21;
            dataGridViewDR.RowValidated += dataGridViewDR_RowValidated;
            dataGridViewDR.UserAddedRow += dataGridViewDR_UserAddedRow;
            dataGridViewDR.UserDeletingRow += dataGridViewDR_UserDeletingRow;
            // 
            // columnDRType
            // 
            columnDRType.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnDRType.HeaderText = "Type";
            columnDRType.Name = "columnDRType";
            // 
            // columnDRAmount
            // 
            columnDRAmount.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnDRAmount.HeaderText = "Amount";
            columnDRAmount.Name = "columnDRAmount";
            columnDRAmount.Width = 76;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(6, 251);
            label20.Name = "label20";
            label20.Size = new Size(108, 15);
            label20.TabIndex = 20;
            label20.Text = "Damage reduction:";
            // 
            // upDownFlatFootAC
            // 
            upDownFlatFootAC.Location = new Point(156, 32);
            upDownFlatFootAC.Minimum = new decimal(new int[] { 10, 0, 0, int.MinValue });
            upDownFlatFootAC.Name = "upDownFlatFootAC";
            upDownFlatFootAC.Size = new Size(69, 23);
            upDownFlatFootAC.TabIndex = 5;
            upDownFlatFootAC.Value = new decimal(new int[] { 10, 0, 0, 0 });
            upDownFlatFootAC.ValueChanged += upDownFlatFootAC_ValueChanged;
            upDownFlatFootAC.Enter += upDown_Enter;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(156, 14);
            label17.Name = "label17";
            label17.Size = new Size(69, 15);
            label17.TabIndex = 4;
            label17.Text = "Flat-footed:";
            // 
            // upDownTouchAC
            // 
            upDownTouchAC.Location = new Point(81, 32);
            upDownTouchAC.Minimum = new decimal(new int[] { 10, 0, 0, int.MinValue });
            upDownTouchAC.Name = "upDownTouchAC";
            upDownTouchAC.Size = new Size(69, 23);
            upDownTouchAC.TabIndex = 3;
            upDownTouchAC.Value = new decimal(new int[] { 10, 0, 0, 0 });
            upDownTouchAC.ValueChanged += upDownTouchAC_ValueChanged;
            upDownTouchAC.Enter += upDown_Enter;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(81, 14);
            label16.Name = "label16";
            label16.Size = new Size(43, 15);
            label16.TabIndex = 2;
            label16.Text = "Touch:";
            // 
            // upDownAC
            // 
            upDownAC.Location = new Point(6, 32);
            upDownAC.Minimum = new decimal(new int[] { 10, 0, 0, int.MinValue });
            upDownAC.Name = "upDownAC";
            upDownAC.Size = new Size(69, 23);
            upDownAC.TabIndex = 1;
            upDownAC.Value = new decimal(new int[] { 10, 0, 0, 0 });
            upDownAC.ValueChanged += upDownAC_ValueChanged;
            upDownAC.Enter += upDown_Enter;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(6, 14);
            label15.Name = "label15";
            label15.Size = new Size(26, 15);
            label15.TabIndex = 0;
            label15.Text = "AC:";
            // 
            // tabPageOffense
            // 
            tabPageOffense.Controls.Add(groupSeperator5);
            tabPageOffense.Controls.Add(textBoxRoutineOption);
            tabPageOffense.Controls.Add(label44);
            tabPageOffense.Controls.Add(linkLabelRemoveAttack);
            tabPageOffense.Controls.Add(linkLabelAddAttack);
            tabPageOffense.Controls.Add(comboBoxAtkRoutine);
            tabPageOffense.Controls.Add(buttonEditSpeed);
            tabPageOffense.Controls.Add(pictureBoxInfoSpecialActions);
            tabPageOffense.Controls.Add(pictureBoxInfoAtkOptions);
            tabPageOffense.Controls.Add(comboBoxReach);
            tabPageOffense.Controls.Add(comboBoxSpace);
            tabPageOffense.Controls.Add(textBoxSpeed);
            tabPageOffense.Controls.Add(dataGridViewSpecialActions);
            tabPageOffense.Controls.Add(label35);
            tabPageOffense.Controls.Add(dataGridViewAttackOptions);
            tabPageOffense.Controls.Add(label34);
            tabPageOffense.Controls.Add(label32);
            tabPageOffense.Controls.Add(label33);
            tabPageOffense.Controls.Add(upDownGrapple);
            tabPageOffense.Controls.Add(label31);
            tabPageOffense.Controls.Add(upDownBaseAttack);
            tabPageOffense.Controls.Add(label30);
            tabPageOffense.Controls.Add(dataGridViewAttacks);
            tabPageOffense.Controls.Add(label29);
            tabPageOffense.Controls.Add(label28);
            tabPageOffense.Location = new Point(4, 24);
            tabPageOffense.Name = "tabPageOffense";
            tabPageOffense.Size = new Size(593, 725);
            tabPageOffense.TabIndex = 2;
            tabPageOffense.Text = "Offense";
            tabPageOffense.UseVisualStyleBackColor = true;
            // 
            // groupSeperator5
            // 
            groupSeperator5.Location = new Point(3, 68);
            groupSeperator5.Name = "groupSeperator5";
            groupSeperator5.Size = new Size(587, 20);
            groupSeperator5.TabIndex = 32;
            groupSeperator5.Text = "Attack routines";
            // 
            // textBoxRoutineOption
            // 
            textBoxRoutineOption.Location = new Point(5, 155);
            textBoxRoutineOption.Name = "textBoxRoutineOption";
            textBoxRoutineOption.Size = new Size(225, 23);
            textBoxRoutineOption.TabIndex = 16;
            textBoxRoutineOption.TextChanged += textBoxRoutineOption_TextChanged;
            // 
            // label44
            // 
            label44.AutoSize = true;
            label44.Location = new Point(5, 134);
            label44.Name = "label44";
            label44.Size = new Size(47, 15);
            label44.TabIndex = 15;
            label44.Text = "Option:";
            // 
            // linkLabelRemoveAttack
            // 
            linkLabelRemoveAttack.AutoSize = true;
            linkLabelRemoveAttack.Location = new Point(95, 97);
            linkLabelRemoveAttack.Name = "linkLabelRemoveAttack";
            linkLabelRemoveAttack.Size = new Size(50, 15);
            linkLabelRemoveAttack.TabIndex = 14;
            linkLabelRemoveAttack.TabStop = true;
            linkLabelRemoveAttack.Text = "Remove";
            linkLabelRemoveAttack.LinkClicked += linkLabelRemoveAttack_LinkClicked;
            // 
            // linkLabelAddAttack
            // 
            linkLabelAddAttack.AutoSize = true;
            linkLabelAddAttack.Location = new Point(60, 97);
            linkLabelAddAttack.Name = "linkLabelAddAttack";
            linkLabelAddAttack.Size = new Size(29, 15);
            linkLabelAddAttack.TabIndex = 13;
            linkLabelAddAttack.TabStop = true;
            linkLabelAddAttack.Text = "Add";
            linkLabelAddAttack.LinkClicked += linkLabelAddAttack_LinkClicked;
            // 
            // comboBoxAtkRoutine
            // 
            comboBoxAtkRoutine.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxAtkRoutine.FormattingEnabled = true;
            comboBoxAtkRoutine.Location = new Point(3, 94);
            comboBoxAtkRoutine.Name = "comboBoxAtkRoutine";
            comboBoxAtkRoutine.Size = new Size(51, 23);
            comboBoxAtkRoutine.TabIndex = 12;
            comboBoxAtkRoutine.SelectedIndexChanged += comboBoxAtkRoutine_SelectedIndexChanged;
            // 
            // buttonEditSpeed
            // 
            buttonEditSpeed.Location = new Point(260, 29);
            buttonEditSpeed.Name = "buttonEditSpeed";
            buttonEditSpeed.Size = new Size(24, 23);
            buttonEditSpeed.TabIndex = 2;
            buttonEditSpeed.Text = "...";
            buttonEditSpeed.UseVisualStyleBackColor = true;
            buttonEditSpeed.Click += buttonEditSpeed_Click;
            // 
            // pictureBoxInfoSpecialActions
            // 
            pictureBoxInfoSpecialActions.Image = Properties.Resources.Help;
            pictureBoxInfoSpecialActions.Location = new Point(96, 562);
            pictureBoxInfoSpecialActions.Name = "pictureBoxInfoSpecialActions";
            pictureBoxInfoSpecialActions.Size = new Size(16, 16);
            pictureBoxInfoSpecialActions.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxInfoSpecialActions.TabIndex = 31;
            pictureBoxInfoSpecialActions.TabStop = false;
            // 
            // pictureBoxInfoAtkOptions
            // 
            pictureBoxInfoAtkOptions.Image = Properties.Resources.Help;
            pictureBoxInfoAtkOptions.Location = new Point(96, 382);
            pictureBoxInfoAtkOptions.Name = "pictureBoxInfoAtkOptions";
            pictureBoxInfoAtkOptions.Size = new Size(16, 16);
            pictureBoxInfoAtkOptions.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxInfoAtkOptions.TabIndex = 30;
            pictureBoxInfoAtkOptions.TabStop = false;
            // 
            // comboBoxReach
            // 
            comboBoxReach.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxReach.FormattingEnabled = true;
            comboBoxReach.Items.AddRange(new object[] { "0", "5", "10", "15", "20", "30" });
            comboBoxReach.Location = new Point(526, 28);
            comboBoxReach.Name = "comboBoxReach";
            comboBoxReach.Size = new Size(58, 23);
            comboBoxReach.TabIndex = 10;
            comboBoxReach.SelectedIndexChanged += comboBoxReach_SelectedIndexChanged;
            // 
            // comboBoxSpace
            // 
            comboBoxSpace.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSpace.FormattingEnabled = true;
            comboBoxSpace.Items.AddRange(new object[] { "1/2", "1", "2-1/2", "5", "10", "15", "20", "30" });
            comboBoxSpace.Location = new Point(447, 28);
            comboBoxSpace.Name = "comboBoxSpace";
            comboBoxSpace.Size = new Size(58, 23);
            comboBoxSpace.TabIndex = 8;
            comboBoxSpace.SelectedIndexChanged += comboBoxSpace_SelectedIndexChanged;
            // 
            // textBoxSpeed
            // 
            textBoxSpeed.Location = new Point(3, 29);
            textBoxSpeed.Name = "textBoxSpeed";
            textBoxSpeed.Size = new Size(251, 23);
            textBoxSpeed.TabIndex = 1;
            textBoxSpeed.Text = "30 ft. (6 squares)";
            textBoxSpeed.TextChanged += textBoxSpeed_TextChanged;
            textBoxSpeed.Enter += textBox_Enter;
            // 
            // dataGridViewSpecialActions
            // 
            dataGridViewSpecialActions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSpecialActions.Columns.AddRange(new DataGridViewColumn[] { columnSpecialAction });
            dataGridViewSpecialActions.Location = new Point(3, 581);
            dataGridViewSpecialActions.Name = "dataGridViewSpecialActions";
            dataGridViewSpecialActions.Size = new Size(582, 128);
            dataGridViewSpecialActions.TabIndex = 22;
            dataGridViewSpecialActions.RowValidated += dataGridViewSpecialActions_RowValidated;
            dataGridViewSpecialActions.UserAddedRow += dataGridViewSpecialActions_UserAddedRow;
            dataGridViewSpecialActions.UserDeletingRow += dataGridViewSpecialActions_UserDeletingRow;
            // 
            // columnSpecialAction
            // 
            columnSpecialAction.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnSpecialAction.HeaderText = "Action";
            columnSpecialAction.Name = "columnSpecialAction";
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Location = new Point(3, 563);
            label35.Name = "label35";
            label35.Size = new Size(90, 15);
            label35.TabIndex = 21;
            label35.Text = "Special Actions:";
            // 
            // dataGridViewAttackOptions
            // 
            dataGridViewAttackOptions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAttackOptions.Columns.AddRange(new DataGridViewColumn[] { columnAtkOptionDescription });
            dataGridViewAttackOptions.Location = new Point(3, 401);
            dataGridViewAttackOptions.Name = "dataGridViewAttackOptions";
            dataGridViewAttackOptions.Size = new Size(582, 128);
            dataGridViewAttackOptions.TabIndex = 20;
            dataGridViewAttackOptions.RowValidated += dataGridViewAttackOptions_RowValidated;
            dataGridViewAttackOptions.UserAddedRow += dataGridViewAttackOptions_UserAddedRow;
            dataGridViewAttackOptions.UserDeletingRow += dataGridViewAttackOptions_UserDeletingRow;
            // 
            // columnAtkOptionDescription
            // 
            columnAtkOptionDescription.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnAtkOptionDescription.HeaderText = "Option";
            columnAtkOptionDescription.Name = "columnAtkOptionDescription";
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Location = new Point(3, 383);
            label34.Name = "label34";
            label34.Size = new Size(87, 15);
            label34.TabIndex = 19;
            label34.Text = "Attack options:";
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Location = new Point(526, 11);
            label32.Name = "label32";
            label32.Size = new Size(42, 15);
            label32.TabIndex = 9;
            label32.Text = "Reach:";
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Location = new Point(447, 11);
            label33.Name = "label33";
            label33.Size = new Size(41, 15);
            label33.TabIndex = 7;
            label33.Text = "Space:";
            // 
            // upDownGrapple
            // 
            upDownGrapple.Location = new Point(371, 29);
            upDownGrapple.Minimum = new decimal(new int[] { 20, 0, 0, int.MinValue });
            upDownGrapple.Name = "upDownGrapple";
            upDownGrapple.Size = new Size(54, 23);
            upDownGrapple.TabIndex = 6;
            upDownGrapple.ValueChanged += upDownGrapple_ValueChanged;
            upDownGrapple.Enter += upDown_Enter;
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Location = new Point(371, 11);
            label31.Name = "label31";
            label31.Size = new Size(29, 15);
            label31.TabIndex = 5;
            label31.Text = "Grp:";
            // 
            // upDownBaseAttack
            // 
            upDownBaseAttack.Location = new Point(298, 29);
            upDownBaseAttack.Name = "upDownBaseAttack";
            upDownBaseAttack.Size = new Size(54, 23);
            upDownBaseAttack.TabIndex = 4;
            upDownBaseAttack.ValueChanged += upDownBaseAttack_ValueChanged;
            upDownBaseAttack.Enter += upDown_Enter;
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Location = new Point(298, 11);
            label30.Name = "label30";
            label30.Size = new Size(55, 15);
            label30.TabIndex = 3;
            label30.Text = "Base Atk:";
            // 
            // dataGridViewAttacks
            // 
            dataGridViewAttacks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAttacks.Columns.AddRange(new DataGridViewColumn[] { columnAttackType, columnCombatWeapon, columnCombatDamage, columnCombatCrit });
            dataGridViewAttacks.Location = new Point(3, 218);
            dataGridViewAttacks.Name = "dataGridViewAttacks";
            dataGridViewAttacks.Size = new Size(582, 134);
            dataGridViewAttacks.TabIndex = 18;
            dataGridViewAttacks.RowValidated += dataGridViewAttacks_RowValidated;
            dataGridViewAttacks.UserAddedRow += dataGridViewAttacks_UserAddedRow;
            dataGridViewAttacks.UserDeletingRow += dataGridViewAttacks_UserDeletingRow;
            // 
            // columnAttackType
            // 
            columnAttackType.HeaderText = "Type";
            columnAttackType.Items.AddRange(new object[] { "Melee", "Ranged", "Melee touch", "Ranged touch" });
            columnAttackType.Name = "columnAttackType";
            columnAttackType.Width = 130;
            // 
            // columnCombatWeapon
            // 
            columnCombatWeapon.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnCombatWeapon.HeaderText = "Weapon/Atk";
            columnCombatWeapon.Name = "columnCombatWeapon";
            // 
            // columnCombatDamage
            // 
            columnCombatDamage.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnCombatDamage.HeaderText = "Damage";
            columnCombatDamage.Name = "columnCombatDamage";
            columnCombatDamage.Width = 76;
            // 
            // columnCombatCrit
            // 
            columnCombatCrit.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnCombatCrit.HeaderText = "Crit";
            columnCombatCrit.Name = "columnCombatCrit";
            columnCombatCrit.Width = 51;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new Point(5, 200);
            label29.Name = "label29";
            label29.Size = new Size(49, 15);
            label29.TabIndex = 17;
            label29.Text = "Attacks:";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(3, 11);
            label28.Name = "label28";
            label28.Size = new Size(42, 15);
            label28.TabIndex = 0;
            label28.Text = "Speed:";
            // 
            // tabPageSpells
            // 
            tabPageSpells.Controls.Add(panelSpellClass);
            tabPageSpells.Controls.Add(panel3);
            tabPageSpells.Controls.Add(panel2);
            tabPageSpells.Location = new Point(4, 24);
            tabPageSpells.Name = "tabPageSpells";
            tabPageSpells.Padding = new Padding(3);
            tabPageSpells.Size = new Size(593, 725);
            tabPageSpells.TabIndex = 4;
            tabPageSpells.Text = "Spellcasting";
            tabPageSpells.UseVisualStyleBackColor = true;
            // 
            // panelSpellClass
            // 
            panelSpellClass.Controls.Add(linkLabelImportSpells);
            panelSpellClass.Controls.Add(panelDomains);
            panelSpellClass.Controls.Add(checkBoxDomains);
            panelSpellClass.Controls.Add(checkBoxPreparesSpells);
            panelSpellClass.Controls.Add(upDownSpellFail);
            panelSpellClass.Controls.Add(label42);
            panelSpellClass.Controls.Add(dataGridViewSpells);
            panelSpellClass.Controls.Add(upDownSpellsPerDay);
            panelSpellClass.Controls.Add(labelSpellsPerDay);
            panelSpellClass.Controls.Add(comboBoxSpellLevel);
            panelSpellClass.Controls.Add(label39);
            panelSpellClass.Controls.Add(groupSeperator1);
            panelSpellClass.Controls.Add(upDownSpellPen);
            panelSpellClass.Controls.Add(label38);
            panelSpellClass.Controls.Add(upDownCasterLevel);
            panelSpellClass.Controls.Add(label37);
            panelSpellClass.Dock = DockStyle.Top;
            panelSpellClass.Location = new Point(3, 254);
            panelSpellClass.Name = "panelSpellClass";
            panelSpellClass.Size = new Size(587, 470);
            panelSpellClass.TabIndex = 5;
            panelSpellClass.Visible = false;
            // 
            // linkLabelImportSpells
            // 
            linkLabelImportSpells.AutoSize = true;
            linkLabelImportSpells.Location = new Point(539, 126);
            linkLabelImportSpells.Name = "linkLabelImportSpells";
            linkLabelImportSpells.Size = new Size(43, 15);
            linkLabelImportSpells.TabIndex = 14;
            linkLabelImportSpells.TabStop = true;
            linkLabelImportSpells.Text = "Import";
            linkLabelImportSpells.LinkClicked += linkLabelImportSpells_LinkClicked;
            // 
            // panelDomains
            // 
            panelDomains.Controls.Add(groupSeperator2);
            panelDomains.Controls.Add(label41);
            panelDomains.Controls.Add(textBoxDeity);
            panelDomains.Controls.Add(dataGridViewDomains);
            panelDomains.Dock = DockStyle.Bottom;
            panelDomains.Location = new Point(0, 311);
            panelDomains.Name = "panelDomains";
            panelDomains.Size = new Size(587, 159);
            panelDomains.TabIndex = 24;
            panelDomains.Visible = false;
            // 
            // groupSeperator2
            // 
            groupSeperator2.Location = new Point(3, 2);
            groupSeperator2.Name = "groupSeperator2";
            groupSeperator2.Size = new Size(581, 20);
            groupSeperator2.TabIndex = 26;
            groupSeperator2.Text = "Cleric domains";
            // 
            // label41
            // 
            label41.AutoSize = true;
            label41.Location = new Point(3, 26);
            label41.Name = "label41";
            label41.Size = new Size(37, 15);
            label41.TabIndex = 25;
            label41.Text = "Deity:";
            // 
            // textBoxDeity
            // 
            textBoxDeity.Location = new Point(3, 44);
            textBoxDeity.Name = "textBoxDeity";
            textBoxDeity.Size = new Size(355, 23);
            textBoxDeity.TabIndex = 0;
            textBoxDeity.TextChanged += textBoxDeity_TextChanged;
            // 
            // dataGridViewDomains
            // 
            dataGridViewDomains.AllowUserToAddRows = false;
            dataGridViewDomains.AllowUserToDeleteRows = false;
            dataGridViewDomains.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDomains.Columns.AddRange(new DataGridViewColumn[] { columnDomainName, columnDomainDescription });
            dataGridViewDomains.Location = new Point(3, 73);
            dataGridViewDomains.Name = "dataGridViewDomains";
            dataGridViewDomains.Size = new Size(581, 83);
            dataGridViewDomains.TabIndex = 1;
            dataGridViewDomains.RowValidating += dataGridViewDomains_RowValidating;
            // 
            // columnDomainName
            // 
            columnDomainName.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnDomainName.HeaderText = "Domain";
            columnDomainName.Name = "columnDomainName";
            columnDomainName.Width = 74;
            // 
            // columnDomainDescription
            // 
            columnDomainDescription.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnDomainDescription.HeaderText = "Description";
            columnDomainDescription.Name = "columnDomainDescription";
            // 
            // checkBoxDomains
            // 
            checkBoxDomains.AutoSize = true;
            checkBoxDomains.Location = new Point(396, 28);
            checkBoxDomains.Name = "checkBoxDomains";
            checkBoxDomains.Size = new Size(95, 19);
            checkBoxDomains.TabIndex = 7;
            checkBoxDomains.Text = "Has domains";
            checkBoxDomains.UseVisualStyleBackColor = true;
            checkBoxDomains.CheckedChanged += checkBoxDomains_CheckedChanged;
            // 
            // checkBoxPreparesSpells
            // 
            checkBoxPreparesSpells.AutoSize = true;
            checkBoxPreparesSpells.Checked = true;
            checkBoxPreparesSpells.CheckState = CheckState.Checked;
            checkBoxPreparesSpells.Location = new Point(287, 29);
            checkBoxPreparesSpells.Name = "checkBoxPreparesSpells";
            checkBoxPreparesSpells.Size = new Size(103, 19);
            checkBoxPreparesSpells.TabIndex = 6;
            checkBoxPreparesSpells.Text = "Prepares spells";
            checkBoxPreparesSpells.UseVisualStyleBackColor = true;
            checkBoxPreparesSpells.CheckedChanged += checkBoxPreparesSpells_CheckedChanged;
            // 
            // upDownSpellFail
            // 
            upDownSpellFail.Location = new Point(196, 28);
            upDownSpellFail.Name = "upDownSpellFail";
            upDownSpellFail.Size = new Size(70, 23);
            upDownSpellFail.TabIndex = 5;
            upDownSpellFail.ValueChanged += upDownSpellFail_ValueChanged;
            upDownSpellFail.Enter += upDown_Enter;
            // 
            // label42
            // 
            label42.AutoSize = true;
            label42.Location = new Point(196, 10);
            label42.Name = "label42";
            label42.Size = new Size(54, 15);
            label42.TabIndex = 4;
            label42.Text = "Spell fail:";
            // 
            // dataGridViewSpells
            // 
            dataGridViewSpells.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSpells.Columns.AddRange(new DataGridViewColumn[] { columnSpellName, columnSpellsAtk, columnSpellsDC, Column7, columnSpellsDomain });
            dataGridViewSpells.Location = new Point(3, 147);
            dataGridViewSpells.Name = "dataGridViewSpells";
            dataGridViewSpells.Size = new Size(581, 158);
            dataGridViewSpells.TabIndex = 13;
            dataGridViewSpells.RowValidated += dataGridViewSpells_RowValidated;
            dataGridViewSpells.UserAddedRow += dataGridViewSpells_UserAddedRow;
            dataGridViewSpells.UserDeletingRow += dataGridViewSpells_UserDeletingRow;
            // 
            // columnSpellName
            // 
            columnSpellName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnSpellName.HeaderText = "Spell";
            columnSpellName.Name = "columnSpellName";
            // 
            // columnSpellsAtk
            // 
            columnSpellsAtk.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnSpellsAtk.HeaderText = "Attack";
            columnSpellsAtk.Name = "columnSpellsAtk";
            columnSpellsAtk.Width = 66;
            // 
            // columnSpellsDC
            // 
            columnSpellsDC.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnSpellsDC.HeaderText = "DC";
            columnSpellsDC.Name = "columnSpellsDC";
            columnSpellsDC.Width = 48;
            // 
            // Column7
            // 
            Column7.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column7.HeaderText = "CL";
            Column7.Name = "Column7";
            Column7.Width = 46;
            // 
            // columnSpellsDomain
            // 
            columnSpellsDomain.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnSpellsDomain.HeaderText = "Domain";
            columnSpellsDomain.Name = "columnSpellsDomain";
            columnSpellsDomain.Resizable = DataGridViewTriState.True;
            columnSpellsDomain.SortMode = DataGridViewColumnSortMode.Automatic;
            columnSpellsDomain.Width = 74;
            // 
            // upDownSpellsPerDay
            // 
            upDownSpellsPerDay.Location = new Point(98, 118);
            upDownSpellsPerDay.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            upDownSpellsPerDay.Name = "upDownSpellsPerDay";
            upDownSpellsPerDay.Size = new Size(64, 23);
            upDownSpellsPerDay.TabIndex = 12;
            upDownSpellsPerDay.ValueChanged += upDownSpellsPerDay_ValueChanged;
            upDownSpellsPerDay.Enter += upDown_Enter;
            // 
            // labelSpellsPerDay
            // 
            labelSpellsPerDay.AutoSize = true;
            labelSpellsPerDay.Location = new Point(98, 100);
            labelSpellsPerDay.Name = "labelSpellsPerDay";
            labelSpellsPerDay.Size = new Size(64, 15);
            labelSpellsPerDay.TabIndex = 11;
            labelSpellsPerDay.Text = "Spells/day:";
            // 
            // comboBoxSpellLevel
            // 
            comboBoxSpellLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSpellLevel.FormattingEnabled = true;
            comboBoxSpellLevel.Items.AddRange(new object[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
            comboBoxSpellLevel.Location = new Point(3, 118);
            comboBoxSpellLevel.Name = "comboBoxSpellLevel";
            comboBoxSpellLevel.Size = new Size(70, 23);
            comboBoxSpellLevel.TabIndex = 10;
            comboBoxSpellLevel.SelectedIndexChanged += comboBoxSpellLevel_SelectedIndexChanged;
            // 
            // label39
            // 
            label39.AutoSize = true;
            label39.Location = new Point(3, 100);
            label39.Name = "label39";
            label39.Size = new Size(37, 15);
            label39.TabIndex = 9;
            label39.Text = "Level:";
            // 
            // groupSeperator1
            // 
            groupSeperator1.Location = new Point(3, 71);
            groupSeperator1.Name = "groupSeperator1";
            groupSeperator1.Size = new Size(581, 20);
            groupSeperator1.TabIndex = 8;
            groupSeperator1.Text = "Spells";
            // 
            // upDownSpellPen
            // 
            upDownSpellPen.Location = new Point(98, 28);
            upDownSpellPen.Name = "upDownSpellPen";
            upDownSpellPen.Size = new Size(70, 23);
            upDownSpellPen.TabIndex = 3;
            upDownSpellPen.ValueChanged += upDownSpellPen_ValueChanged;
            upDownSpellPen.Enter += upDown_Enter;
            // 
            // label38
            // 
            label38.AutoSize = true;
            label38.Location = new Point(98, 10);
            label38.Name = "label38";
            label38.Size = new Size(58, 15);
            label38.TabIndex = 2;
            label38.Text = "Spell pen:";
            // 
            // upDownCasterLevel
            // 
            upDownCasterLevel.Location = new Point(3, 28);
            upDownCasterLevel.Name = "upDownCasterLevel";
            upDownCasterLevel.Size = new Size(70, 23);
            upDownCasterLevel.TabIndex = 1;
            upDownCasterLevel.ValueChanged += upDownCasterLevel_ValueChanged;
            upDownCasterLevel.Enter += upDown_Enter;
            // 
            // label37
            // 
            label37.AutoSize = true;
            label37.Location = new Point(3, 10);
            label37.Name = "label37";
            label37.Size = new Size(70, 15);
            label37.TabIndex = 0;
            label37.Text = "Caster level:";
            // 
            // panel3
            // 
            panel3.Controls.Add(groupSeperator4);
            panel3.Controls.Add(comboBoxCastingClass);
            panel3.Controls.Add(linkLabelRemoveSpellClass);
            panel3.Controls.Add(linkLabelEditSpellClass);
            panel3.Controls.Add(linkLabelAddSpellClass);
            panel3.Controls.Add(label36);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(3, 174);
            panel3.Name = "panel3";
            panel3.Size = new Size(587, 80);
            panel3.TabIndex = 8;
            // 
            // groupSeperator4
            // 
            groupSeperator4.Location = new Point(3, 8);
            groupSeperator4.Name = "groupSeperator4";
            groupSeperator4.Size = new Size(580, 20);
            groupSeperator4.TabIndex = 0;
            groupSeperator4.Text = "Spellcasting";
            // 
            // comboBoxCastingClass
            // 
            comboBoxCastingClass.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCastingClass.FormattingEnabled = true;
            comboBoxCastingClass.Location = new Point(3, 49);
            comboBoxCastingClass.Name = "comboBoxCastingClass";
            comboBoxCastingClass.Size = new Size(165, 23);
            comboBoxCastingClass.TabIndex = 1;
            comboBoxCastingClass.SelectedIndexChanged += comboBoxCastingClass_SelectedIndexChanged_1;
            // 
            // linkLabelRemoveSpellClass
            // 
            linkLabelRemoveSpellClass.AutoSize = true;
            linkLabelRemoveSpellClass.Location = new Point(242, 52);
            linkLabelRemoveSpellClass.Name = "linkLabelRemoveSpellClass";
            linkLabelRemoveSpellClass.Size = new Size(50, 15);
            linkLabelRemoveSpellClass.TabIndex = 4;
            linkLabelRemoveSpellClass.TabStop = true;
            linkLabelRemoveSpellClass.Text = "Remove";
            linkLabelRemoveSpellClass.Visible = false;
            linkLabelRemoveSpellClass.LinkClicked += linkLabelRemoveSpellClass_LinkClicked;
            // 
            // linkLabelEditSpellClass
            // 
            linkLabelEditSpellClass.AutoSize = true;
            linkLabelEditSpellClass.Location = new Point(209, 52);
            linkLabelEditSpellClass.Name = "linkLabelEditSpellClass";
            linkLabelEditSpellClass.Size = new Size(27, 15);
            linkLabelEditSpellClass.TabIndex = 3;
            linkLabelEditSpellClass.TabStop = true;
            linkLabelEditSpellClass.Text = "Edit";
            linkLabelEditSpellClass.Visible = false;
            linkLabelEditSpellClass.LinkClicked += linkLabelEditSpellClass_LinkClicked;
            // 
            // linkLabelAddSpellClass
            // 
            linkLabelAddSpellClass.AutoSize = true;
            linkLabelAddSpellClass.Location = new Point(174, 52);
            linkLabelAddSpellClass.Name = "linkLabelAddSpellClass";
            linkLabelAddSpellClass.Size = new Size(29, 15);
            linkLabelAddSpellClass.TabIndex = 2;
            linkLabelAddSpellClass.TabStop = true;
            linkLabelAddSpellClass.Text = "Add";
            linkLabelAddSpellClass.LinkClicked += linkLabelAddSpellClass_LinkClicked;
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Location = new Point(3, 31);
            label36.Name = "label36";
            label36.Size = new Size(37, 15);
            label36.TabIndex = 5;
            label36.Text = "Class:";
            // 
            // panel2
            // 
            panel2.Controls.Add(linkLabelRemoveFrequency);
            panel2.Controls.Add(linkLabelEditFrequency);
            panel2.Controls.Add(linkLabelAddFreqency);
            panel2.Controls.Add(comboBoxFrequency);
            panel2.Controls.Add(label53);
            panel2.Controls.Add(upDownSACasterLevel);
            panel2.Controls.Add(label54);
            panel2.Controls.Add(groupSeperator3);
            panel2.Controls.Add(dataGridViewSpellLike);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(587, 171);
            panel2.TabIndex = 0;
            // 
            // linkLabelRemoveFrequency
            // 
            linkLabelRemoveFrequency.AutoSize = true;
            linkLabelRemoveFrequency.Location = new Point(295, 63);
            linkLabelRemoveFrequency.Name = "linkLabelRemoveFrequency";
            linkLabelRemoveFrequency.Size = new Size(50, 15);
            linkLabelRemoveFrequency.TabIndex = 6;
            linkLabelRemoveFrequency.TabStop = true;
            linkLabelRemoveFrequency.Text = "Remove";
            linkLabelRemoveFrequency.Visible = false;
            linkLabelRemoveFrequency.LinkClicked += linkLabelRemoveFrequency_LinkClicked;
            // 
            // linkLabelEditFrequency
            // 
            linkLabelEditFrequency.AutoSize = true;
            linkLabelEditFrequency.Location = new Point(262, 63);
            linkLabelEditFrequency.Name = "linkLabelEditFrequency";
            linkLabelEditFrequency.Size = new Size(27, 15);
            linkLabelEditFrequency.TabIndex = 5;
            linkLabelEditFrequency.TabStop = true;
            linkLabelEditFrequency.Text = "Edit";
            linkLabelEditFrequency.Visible = false;
            linkLabelEditFrequency.LinkClicked += linkLabelEditFrequency_LinkClicked;
            // 
            // linkLabelAddFreqency
            // 
            linkLabelAddFreqency.AutoSize = true;
            linkLabelAddFreqency.Location = new Point(227, 63);
            linkLabelAddFreqency.Name = "linkLabelAddFreqency";
            linkLabelAddFreqency.Size = new Size(29, 15);
            linkLabelAddFreqency.TabIndex = 4;
            linkLabelAddFreqency.TabStop = true;
            linkLabelAddFreqency.Text = "Add";
            linkLabelAddFreqency.LinkClicked += linkLabelAddFreqency_LinkClicked;
            // 
            // comboBoxFrequency
            // 
            comboBoxFrequency.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFrequency.FormattingEnabled = true;
            comboBoxFrequency.Items.AddRange(new object[] { "At will" });
            comboBoxFrequency.Location = new Point(80, 60);
            comboBoxFrequency.Name = "comboBoxFrequency";
            comboBoxFrequency.Size = new Size(141, 23);
            comboBoxFrequency.TabIndex = 3;
            comboBoxFrequency.SelectedIndexChanged += comboBoxFrequency_SelectedIndexChanged;
            // 
            // label53
            // 
            label53.AutoSize = true;
            label53.Location = new Point(3, 63);
            label53.Name = "label53";
            label53.Size = new Size(65, 15);
            label53.TabIndex = 2;
            label53.Text = "Frequency:";
            // 
            // upDownSACasterLevel
            // 
            upDownSACasterLevel.Location = new Point(80, 31);
            upDownSACasterLevel.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            upDownSACasterLevel.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            upDownSACasterLevel.Name = "upDownSACasterLevel";
            upDownSACasterLevel.Size = new Size(37, 23);
            upDownSACasterLevel.TabIndex = 2;
            upDownSACasterLevel.Value = new decimal(new int[] { 1, 0, 0, 0 });
            upDownSACasterLevel.ValueChanged += upDownSACasterLevel_ValueChanged;
            upDownSACasterLevel.Enter += upDown_Enter;
            // 
            // label54
            // 
            label54.AutoSize = true;
            label54.Location = new Point(4, 33);
            label54.Name = "label54";
            label54.Size = new Size(70, 15);
            label54.TabIndex = 1;
            label54.Text = "Caster level:";
            // 
            // groupSeperator3
            // 
            groupSeperator3.Location = new Point(3, 6);
            groupSeperator3.Name = "groupSeperator3";
            groupSeperator3.Size = new Size(581, 20);
            groupSeperator3.TabIndex = 0;
            groupSeperator3.Text = "Spell-like abilities";
            // 
            // dataGridViewSpellLike
            // 
            dataGridViewSpellLike.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSpellLike.Columns.AddRange(new DataGridViewColumn[] { columnSpellLikeAbility, Column6, columnSpellLikeAttack, columnSpellLikeDC, Column5 });
            dataGridViewSpellLike.Location = new Point(3, 89);
            dataGridViewSpellLike.Name = "dataGridViewSpellLike";
            dataGridViewSpellLike.Size = new Size(581, 77);
            dataGridViewSpellLike.TabIndex = 7;
            dataGridViewSpellLike.RowValidated += dataGridViewSpellLike_RowValidated;
            dataGridViewSpellLike.UserAddedRow += dataGridViewSpellLike_UserAddedRow;
            dataGridViewSpellLike.UserDeletingRow += dataGridViewSpellLike_UserDeletingRow;
            // 
            // columnSpellLikeAbility
            // 
            columnSpellLikeAbility.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnSpellLikeAbility.HeaderText = "Ability";
            columnSpellLikeAbility.Name = "columnSpellLikeAbility";
            // 
            // Column6
            // 
            Column6.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column6.HeaderText = "Description";
            Column6.MinimumWidth = 200;
            Column6.Name = "Column6";
            Column6.Width = 200;
            // 
            // columnSpellLikeAttack
            // 
            columnSpellLikeAttack.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnSpellLikeAttack.HeaderText = "Attack";
            columnSpellLikeAttack.Name = "columnSpellLikeAttack";
            columnSpellLikeAttack.Width = 66;
            // 
            // columnSpellLikeDC
            // 
            columnSpellLikeDC.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnSpellLikeDC.HeaderText = "DC";
            columnSpellLikeDC.Name = "columnSpellLikeDC";
            columnSpellLikeDC.Width = 48;
            // 
            // Column5
            // 
            Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column5.HeaderText = "CL";
            Column5.Name = "Column5";
            Column5.Width = 46;
            // 
            // tabPageSpellBook
            // 
            tabPageSpellBook.Controls.Add(dataGridViewSpellbook);
            tabPageSpellBook.Controls.Add(panel1);
            tabPageSpellBook.Location = new Point(4, 24);
            tabPageSpellBook.Name = "tabPageSpellBook";
            tabPageSpellBook.Size = new Size(593, 725);
            tabPageSpellBook.TabIndex = 6;
            tabPageSpellBook.Text = "Spellbook";
            tabPageSpellBook.UseVisualStyleBackColor = true;
            // 
            // dataGridViewSpellbook
            // 
            dataGridViewSpellbook.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSpellbook.Columns.AddRange(new DataGridViewColumn[] { columnSpellbookSpell });
            dataGridViewSpellbook.Dock = DockStyle.Fill;
            dataGridViewSpellbook.Location = new Point(0, 37);
            dataGridViewSpellbook.Name = "dataGridViewSpellbook";
            dataGridViewSpellbook.Size = new Size(593, 688);
            dataGridViewSpellbook.TabIndex = 0;
            dataGridViewSpellbook.RowValidated += dataGridViewSpellbook_RowValidated;
            dataGridViewSpellbook.UserAddedRow += dataGridViewSpellbook_UserAddedRow;
            dataGridViewSpellbook.UserDeletingRow += dataGridViewSpellbook_UserDeletingRow;
            // 
            // columnSpellbookSpell
            // 
            columnSpellbookSpell.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnSpellbookSpell.HeaderText = "Spell";
            columnSpellbookSpell.Name = "columnSpellbookSpell";
            // 
            // panel1
            // 
            panel1.Controls.Add(linkLabelImportSpellbook);
            panel1.Controls.Add(label52);
            panel1.Controls.Add(comboBoxSpellbookLevel);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(593, 37);
            panel1.TabIndex = 3;
            // 
            // linkLabelImportSpellbook
            // 
            linkLabelImportSpellbook.AutoSize = true;
            linkLabelImportSpellbook.Location = new Point(542, 16);
            linkLabelImportSpellbook.Name = "linkLabelImportSpellbook";
            linkLabelImportSpellbook.Size = new Size(43, 15);
            linkLabelImportSpellbook.TabIndex = 2;
            linkLabelImportSpellbook.TabStop = true;
            linkLabelImportSpellbook.Text = "Import";
            linkLabelImportSpellbook.LinkClicked += linkLabelImportSpellbook_LinkClicked;
            // 
            // label52
            // 
            label52.AutoSize = true;
            label52.Location = new Point(3, 11);
            label52.Name = "label52";
            label52.Size = new Size(37, 15);
            label52.TabIndex = 0;
            label52.Text = "Level:";
            // 
            // comboBoxSpellbookLevel
            // 
            comboBoxSpellbookLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSpellbookLevel.FormattingEnabled = true;
            comboBoxSpellbookLevel.Items.AddRange(new object[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
            comboBoxSpellbookLevel.Location = new Point(46, 8);
            comboBoxSpellbookLevel.Name = "comboBoxSpellbookLevel";
            comboBoxSpellbookLevel.Size = new Size(54, 23);
            comboBoxSpellbookLevel.TabIndex = 1;
            comboBoxSpellbookLevel.SelectedIndexChanged += comboBoxSpellbookLevel_SelectedIndexChanged;
            // 
            // tabPageOther
            // 
            tabPageOther.Controls.Add(linkLabelImportFeats);
            tabPageOther.Controls.Add(linkLabelImportSkills);
            tabPageOther.Controls.Add(pictureBoxInfoSpecialQualities);
            tabPageOther.Controls.Add(checkBoxCha);
            tabPageOther.Controls.Add(checkBoxWis);
            tabPageOther.Controls.Add(checkBoxInt);
            tabPageOther.Controls.Add(checkBoxCon);
            tabPageOther.Controls.Add(checkBoxDex);
            tabPageOther.Controls.Add(checkBoxStr);
            tabPageOther.Controls.Add(dataGridViewSkills);
            tabPageOther.Controls.Add(label51);
            tabPageOther.Controls.Add(dataGridViewFeats);
            tabPageOther.Controls.Add(label50);
            tabPageOther.Controls.Add(dataGridViewSpecialQualities);
            tabPageOther.Controls.Add(label49);
            tabPageOther.Controls.Add(upDownCha);
            tabPageOther.Controls.Add(upDownWis);
            tabPageOther.Controls.Add(upDownInt);
            tabPageOther.Controls.Add(upDownCon);
            tabPageOther.Controls.Add(upDownDex);
            tabPageOther.Controls.Add(upDownStr);
            tabPageOther.Location = new Point(4, 24);
            tabPageOther.Name = "tabPageOther";
            tabPageOther.Size = new Size(593, 725);
            tabPageOther.TabIndex = 3;
            tabPageOther.Text = "Ability Scores";
            tabPageOther.UseVisualStyleBackColor = true;
            // 
            // linkLabelImportFeats
            // 
            linkLabelImportFeats.AutoSize = true;
            linkLabelImportFeats.Location = new Point(539, 228);
            linkLabelImportFeats.Name = "linkLabelImportFeats";
            linkLabelImportFeats.Size = new Size(43, 15);
            linkLabelImportFeats.TabIndex = 32;
            linkLabelImportFeats.TabStop = true;
            linkLabelImportFeats.Text = "Import";
            linkLabelImportFeats.LinkClicked += linkLabelImportFeats_LinkClicked;
            // 
            // linkLabelImportSkills
            // 
            linkLabelImportSkills.AutoSize = true;
            linkLabelImportSkills.Location = new Point(539, 466);
            linkLabelImportSkills.Name = "linkLabelImportSkills";
            linkLabelImportSkills.Size = new Size(43, 15);
            linkLabelImportSkills.TabIndex = 31;
            linkLabelImportSkills.TabStop = true;
            linkLabelImportSkills.Text = "Import";
            linkLabelImportSkills.LinkClicked += linkLabelImportSkills_LinkClicked;
            // 
            // pictureBoxInfoSpecialQualities
            // 
            pictureBoxInfoSpecialQualities.Image = Properties.Resources.Help;
            pictureBoxInfoSpecialQualities.Location = new Point(109, 76);
            pictureBoxInfoSpecialQualities.Name = "pictureBoxInfoSpecialQualities";
            pictureBoxInfoSpecialQualities.Size = new Size(16, 16);
            pictureBoxInfoSpecialQualities.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxInfoSpecialQualities.TabIndex = 30;
            pictureBoxInfoSpecialQualities.TabStop = false;
            // 
            // checkBoxCha
            // 
            checkBoxCha.AutoSize = true;
            checkBoxCha.Checked = true;
            checkBoxCha.CheckState = CheckState.Checked;
            checkBoxCha.Location = new Point(389, 9);
            checkBoxCha.Name = "checkBoxCha";
            checkBoxCha.Size = new Size(50, 19);
            checkBoxCha.TabIndex = 5;
            checkBoxCha.Text = "Cha:";
            checkBoxCha.UseVisualStyleBackColor = true;
            checkBoxCha.CheckedChanged += checkBoxCha_CheckedChanged;
            // 
            // checkBoxWis
            // 
            checkBoxWis.AutoSize = true;
            checkBoxWis.Checked = true;
            checkBoxWis.CheckState = CheckState.Checked;
            checkBoxWis.Location = new Point(313, 9);
            checkBoxWis.Name = "checkBoxWis";
            checkBoxWis.Size = new Size(48, 19);
            checkBoxWis.TabIndex = 4;
            checkBoxWis.Text = "Wis:";
            checkBoxWis.UseVisualStyleBackColor = true;
            checkBoxWis.CheckedChanged += checkBoxWis_CheckedChanged;
            // 
            // checkBoxInt
            // 
            checkBoxInt.AutoSize = true;
            checkBoxInt.Checked = true;
            checkBoxInt.CheckState = CheckState.Checked;
            checkBoxInt.Location = new Point(237, 9);
            checkBoxInt.Name = "checkBoxInt";
            checkBoxInt.Size = new Size(43, 19);
            checkBoxInt.TabIndex = 3;
            checkBoxInt.Text = "Int:";
            checkBoxInt.UseVisualStyleBackColor = true;
            checkBoxInt.CheckedChanged += checkBoxInt_CheckedChanged;
            // 
            // checkBoxCon
            // 
            checkBoxCon.AutoSize = true;
            checkBoxCon.Checked = true;
            checkBoxCon.CheckState = CheckState.Checked;
            checkBoxCon.Location = new Point(161, 9);
            checkBoxCon.Name = "checkBoxCon";
            checkBoxCon.Size = new Size(51, 19);
            checkBoxCon.TabIndex = 2;
            checkBoxCon.Text = "Con:";
            checkBoxCon.UseVisualStyleBackColor = true;
            checkBoxCon.CheckedChanged += checkBoxCon_CheckedChanged;
            // 
            // checkBoxDex
            // 
            checkBoxDex.AutoSize = true;
            checkBoxDex.Checked = true;
            checkBoxDex.CheckState = CheckState.Checked;
            checkBoxDex.Location = new Point(85, 9);
            checkBoxDex.Name = "checkBoxDex";
            checkBoxDex.Size = new Size(48, 19);
            checkBoxDex.TabIndex = 1;
            checkBoxDex.Text = "Dex:";
            checkBoxDex.UseVisualStyleBackColor = true;
            checkBoxDex.CheckedChanged += checkBoxDex_CheckedChanged;
            // 
            // checkBoxStr
            // 
            checkBoxStr.AutoSize = true;
            checkBoxStr.Checked = true;
            checkBoxStr.CheckState = CheckState.Checked;
            checkBoxStr.Location = new Point(9, 9);
            checkBoxStr.Name = "checkBoxStr";
            checkBoxStr.Size = new Size(43, 19);
            checkBoxStr.TabIndex = 0;
            checkBoxStr.Text = "Str:";
            checkBoxStr.UseVisualStyleBackColor = true;
            checkBoxStr.CheckedChanged += checkBoxStr_CheckedChanged;
            // 
            // dataGridViewSkills
            // 
            dataGridViewSkills.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSkills.Columns.AddRange(new DataGridViewColumn[] { ColumnSkill, ColumnSkillMod });
            dataGridViewSkills.Location = new Point(9, 484);
            dataGridViewSkills.Name = "dataGridViewSkills";
            dataGridViewSkills.Size = new Size(573, 233);
            dataGridViewSkills.TabIndex = 29;
            dataGridViewSkills.RowValidated += dataGridViewSkills_RowValidated;
            dataGridViewSkills.UserAddedRow += dataGridViewSkills_UserAddedRow;
            dataGridViewSkills.UserDeletingRow += dataGridViewSkills_UserDeletingRow;
            // 
            // ColumnSkill
            // 
            ColumnSkill.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnSkill.HeaderText = "Skill";
            ColumnSkill.Name = "ColumnSkill";
            ColumnSkill.Resizable = DataGridViewTriState.True;
            // 
            // ColumnSkillMod
            // 
            ColumnSkillMod.HeaderText = "Total Mod";
            ColumnSkillMod.Name = "ColumnSkillMod";
            // 
            // label51
            // 
            label51.AutoSize = true;
            label51.Location = new Point(9, 466);
            label51.Name = "label51";
            label51.Size = new Size(36, 15);
            label51.TabIndex = 28;
            label51.Text = "Skills:";
            // 
            // dataGridViewFeats
            // 
            dataGridViewFeats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFeats.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn3, Column8 });
            dataGridViewFeats.Location = new Point(9, 246);
            dataGridViewFeats.Name = "dataGridViewFeats";
            dataGridViewFeats.Size = new Size(573, 202);
            dataGridViewFeats.TabIndex = 27;
            dataGridViewFeats.RowValidated += dataGridViewFeats_RowValidated;
            dataGridViewFeats.UserAddedRow += dataGridViewFeats_UserAddedRow;
            dataGridViewFeats.UserDeletingRow += dataGridViewFeats_UserDeletingRow;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn3.HeaderText = "Feat";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.Resizable = DataGridViewTriState.True;
            // 
            // Column8
            // 
            Column8.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column8.HeaderText = "Bonus";
            Column8.Name = "Column8";
            Column8.Width = 46;
            // 
            // label50
            // 
            label50.AutoSize = true;
            label50.Location = new Point(9, 228);
            label50.Name = "label50";
            label50.Size = new Size(37, 15);
            label50.TabIndex = 26;
            label50.Text = "Feats:";
            // 
            // dataGridViewSpecialQualities
            // 
            dataGridViewSpecialQualities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSpecialQualities.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn2 });
            dataGridViewSpecialQualities.Location = new Point(9, 95);
            dataGridViewSpecialQualities.Name = "dataGridViewSpecialQualities";
            dataGridViewSpecialQualities.Size = new Size(573, 114);
            dataGridViewSpecialQualities.TabIndex = 25;
            dataGridViewSpecialQualities.RowValidated += dataGridViewSpecialQualities_RowValidated;
            dataGridViewSpecialQualities.UserAddedRow += dataGridViewSpecialQualities_UserAddedRow;
            dataGridViewSpecialQualities.UserDeletingRow += dataGridViewSpecialQualities_UserDeletingRow;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn2.HeaderText = "Quality";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Resizable = DataGridViewTriState.True;
            // 
            // label49
            // 
            label49.AutoSize = true;
            label49.Location = new Point(9, 77);
            label49.Name = "label49";
            label49.Size = new Size(94, 15);
            label49.TabIndex = 24;
            label49.Text = "Special qualities:";
            // 
            // upDownCha
            // 
            upDownCha.Location = new Point(389, 29);
            upDownCha.Name = "upDownCha";
            upDownCha.Size = new Size(52, 23);
            upDownCha.TabIndex = 11;
            upDownCha.Value = new decimal(new int[] { 10, 0, 0, 0 });
            upDownCha.ValueChanged += upDownCha_ValueChanged;
            upDownCha.Enter += upDown_Enter;
            // 
            // upDownWis
            // 
            upDownWis.Location = new Point(313, 29);
            upDownWis.Name = "upDownWis";
            upDownWis.Size = new Size(52, 23);
            upDownWis.TabIndex = 10;
            upDownWis.Value = new decimal(new int[] { 10, 0, 0, 0 });
            upDownWis.ValueChanged += upDownWis_ValueChanged;
            upDownWis.Enter += upDown_Enter;
            // 
            // upDownInt
            // 
            upDownInt.Location = new Point(237, 29);
            upDownInt.Name = "upDownInt";
            upDownInt.Size = new Size(52, 23);
            upDownInt.TabIndex = 9;
            upDownInt.Value = new decimal(new int[] { 10, 0, 0, 0 });
            upDownInt.ValueChanged += upDownInt_ValueChanged;
            upDownInt.Enter += upDown_Enter;
            // 
            // upDownCon
            // 
            upDownCon.Location = new Point(161, 29);
            upDownCon.Name = "upDownCon";
            upDownCon.Size = new Size(52, 23);
            upDownCon.TabIndex = 8;
            upDownCon.Value = new decimal(new int[] { 10, 0, 0, 0 });
            upDownCon.ValueChanged += upDownCon_ValueChanged;
            upDownCon.Enter += upDown_Enter;
            // 
            // upDownDex
            // 
            upDownDex.Location = new Point(85, 29);
            upDownDex.Name = "upDownDex";
            upDownDex.Size = new Size(52, 23);
            upDownDex.TabIndex = 7;
            upDownDex.Value = new decimal(new int[] { 10, 0, 0, 0 });
            upDownDex.ValueChanged += upDownDex_ValueChanged;
            upDownDex.Enter += upDown_Enter;
            // 
            // upDownStr
            // 
            upDownStr.Location = new Point(9, 29);
            upDownStr.Name = "upDownStr";
            upDownStr.Size = new Size(52, 23);
            upDownStr.TabIndex = 6;
            upDownStr.Value = new decimal(new int[] { 10, 0, 0, 0 });
            upDownStr.ValueChanged += upDownStr_ValueChanged;
            upDownStr.Enter += upDown_Enter;
            // 
            // tabPagePossessions
            // 
            tabPagePossessions.Controls.Add(linkLabelImportPossessions);
            tabPagePossessions.Controls.Add(dataGridViewPossessions);
            tabPagePossessions.Location = new Point(4, 24);
            tabPagePossessions.Name = "tabPagePossessions";
            tabPagePossessions.Padding = new Padding(3);
            tabPagePossessions.Size = new Size(593, 725);
            tabPagePossessions.TabIndex = 5;
            tabPagePossessions.Text = "Possessions";
            tabPagePossessions.UseVisualStyleBackColor = true;
            // 
            // linkLabelImportPossessions
            // 
            linkLabelImportPossessions.AutoSize = true;
            linkLabelImportPossessions.Location = new Point(542, 8);
            linkLabelImportPossessions.Name = "linkLabelImportPossessions";
            linkLabelImportPossessions.Size = new Size(43, 15);
            linkLabelImportPossessions.TabIndex = 1;
            linkLabelImportPossessions.TabStop = true;
            linkLabelImportPossessions.Text = "Import";
            linkLabelImportPossessions.LinkClicked += linkLabelImportPossessions_LinkClicked;
            // 
            // dataGridViewPossessions
            // 
            dataGridViewPossessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPossessions.Columns.AddRange(new DataGridViewColumn[] { columnPossessionItem, columnPossessionCombat, columnPossessionMagic });
            dataGridViewPossessions.Location = new Point(6, 26);
            dataGridViewPossessions.Name = "dataGridViewPossessions";
            dataGridViewPossessions.Size = new Size(581, 691);
            dataGridViewPossessions.TabIndex = 0;
            dataGridViewPossessions.RowValidated += dataGridViewPossessions_RowValidated;
            dataGridViewPossessions.UserAddedRow += dataGridViewPossessions_UserAddedRow;
            dataGridViewPossessions.UserDeletingRow += dataGridViewPossessions_UserDeletingRow;
            // 
            // columnPossessionItem
            // 
            columnPossessionItem.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnPossessionItem.HeaderText = "Item";
            columnPossessionItem.Name = "columnPossessionItem";
            // 
            // columnPossessionCombat
            // 
            columnPossessionCombat.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnPossessionCombat.HeaderText = "Combat";
            columnPossessionCombat.Name = "columnPossessionCombat";
            columnPossessionCombat.Width = 56;
            // 
            // columnPossessionMagic
            // 
            columnPossessionMagic.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            columnPossessionMagic.HeaderText = "Magic";
            columnPossessionMagic.Name = "columnPossessionMagic";
            columnPossessionMagic.Width = 46;
            // 
            // tabPageDescription
            // 
            tabPageDescription.Controls.Add(dataGridViewSADefs);
            tabPageDescription.Location = new Point(4, 24);
            tabPageDescription.Name = "tabPageDescription";
            tabPageDescription.Padding = new Padding(3);
            tabPageDescription.Size = new Size(593, 725);
            tabPageDescription.TabIndex = 7;
            tabPageDescription.Text = "Special Abilities";
            tabPageDescription.UseVisualStyleBackColor = true;
            // 
            // dataGridViewSADefs
            // 
            dataGridViewSADefs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewSADefs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSADefs.Columns.AddRange(new DataGridViewColumn[] { Column9, Column10, Column11 });
            dataGridViewSADefs.Location = new Point(6, 6);
            dataGridViewSADefs.Name = "dataGridViewSADefs";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.TopLeft;
            dataGridViewSADefs.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewSADefs.Size = new Size(579, 711);
            dataGridViewSADefs.TabIndex = 0;
            dataGridViewSADefs.RowValidated += dataGridViewSQDefs_RowValidated;
            dataGridViewSADefs.UserAddedRow += dataGridViewSQDefs_UserAddedRow;
            dataGridViewSADefs.UserDeletingRow += dataGridViewSQDefs_UserDeletingRow;
            // 
            // Column9
            // 
            Column9.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column9.HeaderText = "Name";
            Column9.MinimumWidth = 100;
            Column9.Name = "Column9";
            // 
            // Column10
            // 
            Column10.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column10.HeaderText = "Type";
            Column10.Items.AddRange(new object[] { "Sp", "Su", "Ex" });
            Column10.MinimumWidth = 60;
            Column10.Name = "Column10";
            Column10.Width = 60;
            // 
            // Column11
            // 
            Column11.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            Column11.DefaultCellStyle = dataGridViewCellStyle1;
            Column11.HeaderText = "Description";
            Column11.Name = "Column11";
            // 
            // labelNoSelection
            // 
            labelNoSelection.AutoSize = true;
            labelNoSelection.Font = new Font("Segoe UI", 9F);
            labelNoSelection.Location = new Point(461, 368);
            labelNoSelection.Name = "labelNoSelection";
            labelNoSelection.Size = new Size(136, 15);
            labelNoSelection.TabIndex = 30;
            labelNoSelection.Text = "Select a character to edit";
            // 
            // toolTip
            // 
            toolTip.Popup += toolTip_Popup;
            // 
            // addCharacterToolStripMenuItem
            // 
            addCharacterToolStripMenuItem.Name = "addCharacterToolStripMenuItem";
            addCharacterToolStripMenuItem.Size = new Size(193, 22);
            addCharacterToolStripMenuItem.Text = "Add character";
            addCharacterToolStripMenuItem.Click += addCharacterToolStripMenuItem_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(841, 778);
            Controls.Add(tabControlStats);
            Controls.Add(listViewCharacters);
            Controls.Add(toolStrip);
            Controls.Add(labelNoSelection);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "FormMain";
            Text = "Untitled - Stat Block Generator";
            Load += FormMain_Load;
            KeyUp += FormMain_KeyUp;
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            contextMenuList.ResumeLayout(false);
            tabControlStats.ResumeLayout(false);
            tabPageId.ResumeLayout(false);
            tabPageId.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoLanguage).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoAura).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoSenses).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLanguages).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAura).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSenses).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownSpot).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownListen).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownInit).EndInit();
            tabPageDefense.ResumeLayout(false);
            tabPageDefense.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoWeakness).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoImmune).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoDamage).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoDR).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoAC).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownWill).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownRef).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownFort).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownSR).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownHD).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownHP).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWeakness).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewImmune).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewConditionalAC).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDamageQualities).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDR).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownFlatFootAC).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownTouchAC).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownAC).EndInit();
            tabPageOffense.ResumeLayout(false);
            tabPageOffense.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoSpecialActions).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoAtkOptions).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSpecialActions).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAttackOptions).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownGrapple).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownBaseAttack).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAttacks).EndInit();
            tabPageSpells.ResumeLayout(false);
            panelSpellClass.ResumeLayout(false);
            panelSpellClass.PerformLayout();
            panelDomains.ResumeLayout(false);
            panelDomains.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDomains).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownSpellFail).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSpells).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownSpellsPerDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownSpellPen).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownCasterLevel).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)upDownSACasterLevel).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSpellLike).EndInit();
            tabPageSpellBook.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewSpellbook).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabPageOther.ResumeLayout(false);
            tabPageOther.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInfoSpecialQualities).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSkills).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFeats).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSpecialQualities).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownCha).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownWis).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownInt).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownCon).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownDex).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownStr).EndInit();
            tabPagePossessions.ResumeLayout(false);
            tabPagePossessions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPossessions).EndInit();
            tabPageDescription.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewSADefs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip;
        private ToolStripButton toolStripButtonAddCharacter;
        private ImageList listImages;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton toolStripButtonRemoveCharacter;
        private ListView listViewCharacters;
        private ColumnHeader columnHeader1;
        private TabControl tabControlStats;
        private TabPage tabPageId;
        private TabPage tabPageDefense;
        private TabPage tabPageOffense;
        private TabPage tabPageOther;
        private TextBox textBoxCR;
        private Label label2;
        private TextBox textBoxName;
        private Label label1;
        private ComboBox comboBoxSize;
        private Label label6;
        private ComboBox comboBoxAlignment;
        private Label label5;
        private TextBox textBoxClass;
        private Label label4;
        private TextBox textBoxRace;
        private Label label3;
        private ComboBox comboBoxType;
        private Label label7;
        private NumericUpDown upDownInit;
        private Label label9;
        private ComboBox comboBoxSubtype;
        private Label label8;
        private DataGridView dataGridViewSenses;
        private Label label12;
        private NumericUpDown upDownSpot;
        private Label label11;
        private NumericUpDown upDownListen;
        private Label label10;
        private DataGridView dataGridViewAura;
        private Label label13;
        private DataGridView dataGridViewLanguages;
        private Label label14;
        private NumericUpDown upDownFlatFootAC;
        private Label label17;
        private NumericUpDown upDownTouchAC;
        private Label label16;
        private NumericUpDown upDownAC;
        private Label label15;
        private DataGridView dataGridViewDamageQualities;
        private Label label21;
        private DataGridView dataGridViewDR;
        private DataGridViewTextBoxColumn columnDRType;
        private DataGridViewTextBoxColumn columnDRAmount;
        private Label label20;
        private DataGridView dataGridViewConditionalAC;
        private Label label22;
        private DataGridView dataGridViewImmune;
        private Label label23;
        private DataGridViewComboBoxColumn Column1;
        private DataGridViewTextBoxColumn dataGridViewComboBoxColumn2;
        private DataGridViewTextBoxColumn columnDamageQuality;
        private DataGridView dataGridViewWeakness;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private Label label27;
        private NumericUpDown upDownHD;
        private Label label19;
        private NumericUpDown upDownHP;
        private Label label18;
        private NumericUpDown upDownWill;
        private Label label26;
        private NumericUpDown upDownRef;
        private Label label25;
        private NumericUpDown upDownFort;
        private Label label24;
        private NumericUpDown upDownSR;
        private DataGridViewTextBoxColumn columnAuraQuality;
        private DataGridViewTextBoxColumn columnAuraDescription;
        private DataGridViewCheckBoxColumn columnAuraSpell;
        private Label label28;
        private DataGridView dataGridViewAttacks;
        private Label label29;
        private NumericUpDown upDownGrapple;
        private Label label31;
        private NumericUpDown upDownBaseAttack;
        private Label label30;
        private DataGridView dataGridViewAttackOptions;
        private Label label34;
        private Label label32;
        private Label label33;
        private DataGridView dataGridViewSpecialActions;
        private DataGridViewTextBoxColumn columnSpecialAction;
        private Label label35;
        private DataGridViewTextBoxColumn columnAtkOptionDescription;
        private TabPage tabPageSpells;
        private TabPage tabPagePossessions;
        private Panel panelSpellClass;
        private NumericUpDown upDownSpellPen;
        private Label label38;
        private NumericUpDown upDownCasterLevel;
        private Label label37;
        private DataGridView dataGridViewSpells;
        private NumericUpDown upDownSpellsPerDay;
        private Label labelSpellsPerDay;
        private ComboBox comboBoxSpellLevel;
        private Label label39;
        private WindowsSdk.Controls.GroupSeperator groupSeperator1;
        private DataGridView dataGridViewPossessions;
        private NumericUpDown upDownSpellFail;
        private Label label42;
        private TabPage tabPageSpellBook;
        private DataGridView dataGridViewSpellbook;
        private DataGridViewTextBoxColumn columnSpellbookSpell;
        private NumericUpDown upDownCha;
        private NumericUpDown upDownWis;
        private NumericUpDown upDownInt;
        private NumericUpDown upDownCon;
        private NumericUpDown upDownDex;
        private NumericUpDown upDownStr;
        private DataGridView dataGridViewSkills;
        private Label label51;
        private DataGridView dataGridViewFeats;
        private Label label50;
        private DataGridView dataGridViewSpecialQualities;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private Label label49;
        private Label label40;
        private CheckBox checkBoxMonster;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton toolStripButtonGenerate;
        private DataGridViewTextBoxColumn ColumnSkill;
        private DataGridViewTextBoxColumn ColumnSkillMod;
        private ToolStripButton toolStripButtonNew;
        private ToolStripButton toolStripButtonOpen;
        private ToolStripSplitButton toolStripSplitButtonSave;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private TextBox textBoxSpeed;
        private Panel panel2;
        private WindowsSdk.Controls.GroupSeperator groupSeperator3;
        private DataGridView dataGridViewSpellLike;
        private Panel panel3;
        private ComboBox comboBoxCastingClass;
        private LinkLabel linkLabelRemoveSpellClass;
        private LinkLabel linkLabelEditSpellClass;
        private LinkLabel linkLabelAddSpellClass;
        private Label label36;
        private WindowsSdk.Controls.GroupSeperator groupSeperator4;
        private Panel panel1;
        private ComboBox comboBoxSpellbookLevel;
        private Label label52;
        private Label labelNoSelection;
        private NumericUpDown upDownSACasterLevel;
        private Label label54;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewCheckBoxColumn ColumnSenseSpell;
        private DataGridViewTextBoxColumn Column3;
        private ComboBox comboBoxSpace;
        private ComboBox comboBoxReach;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewCheckBoxColumn columnLanguageSpell;
        private CheckBox checkBoxPreparesSpells;
        private ToolTip toolTip;
        private ComboBox comboBoxFrequency;
        private Label label53;
        private DataGridViewTextBoxColumn columnSpellLikeAbility;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn columnSpellLikeAttack;
        private DataGridViewTextBoxColumn columnSpellLikeDC;
        private DataGridViewTextBoxColumn Column5;
        private LinkLabel linkLabelRemoveFrequency;
        private LinkLabel linkLabelEditFrequency;
        private LinkLabel linkLabelAddFreqency;
        private CheckBox checkBoxInt;
        private CheckBox checkBoxCon;
        private CheckBox checkBoxDex;
        private CheckBox checkBoxStr;
        private CheckBox checkBoxCha;
        private CheckBox checkBoxWis;
        private DataGridViewTextBoxColumn columnSpellName;
        private DataGridViewTextBoxColumn columnSpellsAtk;
        private DataGridViewTextBoxColumn columnSpellsDC;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewCheckBoxColumn columnSpellsDomain;
        private Panel panelDomains;
        private WindowsSdk.Controls.GroupSeperator groupSeperator2;
        private Label label41;
        private TextBox textBoxDeity;
        private DataGridView dataGridViewDomains;
        private DataGridViewTextBoxColumn columnDomainName;
        private DataGridViewTextBoxColumn columnDomainDescription;
        private CheckBox checkBoxDomains;
        private DataGridViewTextBoxColumn columnPossessionItem;
        private DataGridViewCheckBoxColumn columnPossessionCombat;
        private DataGridViewCheckBoxColumn columnPossessionMagic;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewCheckBoxColumn Column8;
        private TabPage tabPageDescription;
        private DataGridView dataGridViewSADefs;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewComboBoxColumn Column10;
        private DataGridViewTextBoxColumn Column11;
        private PictureBox pictureBoxInfoLanguage;
        private PictureBox pictureBoxInfoAura;
        private PictureBox pictureBoxInfoSenses;
        private PictureBox pictureBoxInfoWeakness;
        private PictureBox pictureBoxInfoImmune;
        private PictureBox pictureBoxInfoDamage;
        private PictureBox pictureBoxInfoDR;
        private PictureBox pictureBoxInfoAC;
        private PictureBox pictureBoxInfoSpecialActions;
        private PictureBox pictureBoxInfoAtkOptions;
        private PictureBox pictureBoxInfoSpecialQualities;
        private Button buttonEditSpeed;
        private LinkLabel linkLabelImportSkills;
        private LinkLabel linkLabelImportFeats;
        private LinkLabel linkLabelImportPossessions;
        private LinkLabel linkLabelImportSpells;
        private LinkLabel linkLabelImportSpellbook;
        private ComboBox comboBoxAtkRoutine;
        private LinkLabel linkLabelRemoveAttack;
        private LinkLabel linkLabelAddAttack;
        private DataGridViewComboBoxColumn columnAttackType;
        private DataGridViewTextBoxColumn columnCombatWeapon;
        private DataGridViewTextBoxColumn columnCombatDamage;
        private DataGridViewTextBoxColumn columnCombatCrit;
        private TextBox textBoxRoutineOption;
        private Label label44;
        private WindowsSdk.Controls.GroupSeperator groupSeperator5;
        private ContextMenuStrip contextMenuList;
        private ToolStripMenuItem copyToolStripMenuItem;
        private ToolStripMenuItem pasteToolStripMenuItem;
        private ToolStripSeparator toolStripMenuSeperator1;
        private ToolStripMenuItem removeToolStripMenuItem;
        private ToolStripSeparator toolStripMenuSeparator2;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem addCharacterToolStripMenuItem;
    }
}
