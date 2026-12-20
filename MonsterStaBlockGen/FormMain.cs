using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using System.Xml.Linq;
using TaskDlogMessageBox;

namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents the main window of the application.
    /// </summary>
    public partial class FormMain : Form
    {
        private bool loading;
        private string filename;
        private bool isDirty;
        private List<Character> characters;
        private Character? activeCharacter;
        private List<string> alignments;
        private List<string> sizes;
        private List<string> creatureTypes;
        private List<string> creatureSubtypes;
        private List<string> conditionalACItems;
        private List<string> senses;
        private List<string> languages;
        private List<string> energyTypes;
        private Dictionary<string, string> toolTips;

        private Character? copiedCharacter;

        private const string WindowTitle = "Stat Block Generator";

        /// <summary>
        /// Defines the clipboard format used to store a character.
        /// </summary>
        private const string ClipboardFormatCharacter = "StatBlockGenCharacter";

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, IntPtr lParam);

        /// <summary>
        /// Initalizes an instance of the <see cref="FormMain" /> class.
        /// </summary>
        public FormMain()
        {
            InitializeComponent();

            loading = false;
            isDirty = false;
            characters = new List<Character>();
            filename = "";
            alignments = new List<string>();
            sizes = new List<string>();
            creatureTypes = new List<string>();
            creatureSubtypes = new List<string>();
            conditionalACItems = new List<string>();
            senses = new List<string>();
            languages = new List<string>();
            energyTypes = new List<string>();
            toolTips = new Dictionary<string, string>();
        }

        private bool SaveFile()
        {
            if (filename == "")
            {
                return SaveFileAs();
            }

            try
            {
                XDocument doc = new XDocument();
                XElement root = new XElement("characters");
                doc.Add(root);

                foreach (Character character in characters)
                {
                    root.Add(GetCharacterNode(character));
                }

                doc.Save(filename);
                isDirty = false;

                Text = $"{Path.GetFileNameWithoutExtension(filename)} - {WindowTitle}";
                return true;
            }
            catch (Exception ex)
            {
                TaskDialogMessageBox.Show(this, "Encountered a problem while saving the file.", ex.Message, "Save File", StandardButtons.Close, TaskDialogIcon.Error);
                return false;
            }
        }

        private bool SaveFileAs()
        {
            using (SaveFileDialog dlog = new SaveFileDialog())
            {
                dlog.Filter = "NPC stat blocks|*.npc";
                dlog.DefaultExt = "npc";
                dlog.Title = "Save Stat Block File As";

                if (dlog.ShowDialog() != DialogResult.OK)
                    return false;

                filename = dlog.FileName;
                return SaveFile();
            }
        }

        private void OpenFile(string filename)
        {
            try
            {
                XDocument doc = XDocument.Load(filename);
                List<Character> characterList = new List<Character>();

                XElement root = doc.Element("characters");

                foreach (XElement charNode in root.Elements("character"))
                {
                    Character character = new Character();
                    character.IsMonster = charNode.Attribute("monster").Value == "yes";
                    character.Name = charNode.Attribute("name").Value;
                    character.CR = charNode.Attribute("cr").Value;
                    character.Race = charNode.Attribute("race").Value;
                    character.ClassLevel = charNode.Attribute("class").Value;
                    character.Alignment = charNode.Attribute("align").Value;
                    character.Size = Enum.Parse<CreatureSize>(charNode.Attribute("size").Value);
                    character.CreatureType = charNode.Attribute("type").Value;
                    character.CreatureSubtype = charNode.Attribute("subtype").Value;
                    character.Init = int.Parse(charNode.Attribute("init").Value);
                    character.Listen = int.Parse(charNode.Attribute("listen").Value);
                    character.Spot = int.Parse(charNode.Attribute("spot").Value);
                    character.HP = int.Parse(charNode.Attribute("hp").Value);
                    character.HD = int.Parse(charNode.Attribute("hd").Value);
                    character.SR = int.Parse(charNode.Attribute("sr").Value);
                    character.Speed = charNode.Attribute("speed").Value;
                    character.Space = charNode.Attribute("space").Value;
                    character.Reach = charNode.Attribute("reach").Value;

                    XElement abilityScores = charNode.Element("abilityScores");
                    character.Str.Value = int.Parse(abilityScores.Element("str").Attribute("value").Value);
                    character.Str.Enabled = bool.Parse(abilityScores.Element("str").Attribute("enabled").Value);

                    character.Dex.Value = int.Parse(abilityScores.Element("dex").Attribute("value").Value);
                    character.Dex.Enabled = bool.Parse(abilityScores.Element("dex").Attribute("enabled").Value);

                    character.Con.Value = int.Parse(abilityScores.Element("con").Attribute("value").Value);
                    character.Con.Enabled = bool.Parse(abilityScores.Element("con").Attribute("enabled").Value);

                    character.Int.Value = int.Parse(abilityScores.Element("int").Attribute("value").Value);
                    character.Int.Enabled = bool.Parse(abilityScores.Element("int").Attribute("enabled").Value);

                    character.Wis.Value = int.Parse(abilityScores.Element("wis").Attribute("value").Value);
                    character.Wis.Enabled = bool.Parse(abilityScores.Element("wis").Attribute("enabled").Value);

                    character.Cha.Value = int.Parse(abilityScores.Element("cha").Attribute("value").Value);
                    character.Cha.Enabled = bool.Parse(abilityScores.Element("cha").Attribute("enabled").Value);

                    XElement saves = charNode.Element("saves");
                    character.Fort = int.Parse(saves.Attribute("fort").Value);
                    character.Ref = int.Parse(saves.Attribute("ref").Value);
                    character.Will = int.Parse(saves.Attribute("will").Value);

                    foreach (XElement element in charNode.Element("senses").Elements("sense"))
                    {
                        Quality quality = new Quality();
                        quality.Name = element.Attribute("quality").Value;
                        quality.Magical = element.Attribute("magical").Value == "true";

                        character.Senses.Add(quality);
                    }

                    foreach (XElement element in charNode.Element("auras").Elements("aura"))
                    {
                        Aura aura = new Aura();
                        aura.Name = element.Attribute("quality").Value;
                        aura.Description = element.Attribute("description").Value;
                        aura.Magical = element.Attribute("magical").Value == "true";

                        character.Auras.Add(aura);
                    }

                    foreach (XElement element in charNode.Element("languages").Elements("language"))
                    {
                        Quality language = new Quality();
                        language.Name = element.Attribute("name").Value;
                        language.Magical = element.Attribute("magical").Value == "true";

                        character.Languages.Add(language);
                    }

                    XElement acElement = charNode.Element("ac");
                    character.AC = int.Parse(acElement.Attribute("total").Value);
                    character.TouchAC = int.Parse(acElement.Attribute("touch").Value);
                    character.FlatFootAC = int.Parse(acElement.Attribute("flatfoot").Value);

                    foreach (XElement element in acElement.Element("modifers").Elements("modifer"))
                    {
                        character.ACModifiers.Add(element.Attribute("description").Value);
                    }

                    foreach (XElement element in charNode.Element("dr").Elements("item"))
                    {
                        DRItem item = new DRItem();
                        item.DamageType = element.Attribute("type").Value;
                        item.Amount = int.Parse(element.Attribute("amount").Value);

                        character.DamageResistance.Add(item);
                    }

                    foreach (XElement element in charNode.Element("damage").Elements("quality"))
                    {
                        character.DamageQualities.Add(element.Attribute("description").Value);
                    }

                    foreach (XElement element in charNode.Element("immune").Elements("item"))
                    {
                        Immunity immunity = new Immunity();
                        immunity.ImmunityType = element.Attribute("type").Value;
                        immunity.Quality = element.Attribute("quality").Value;

                        character.Immunities.Add(immunity);
                    }

                    foreach (XElement element in charNode.Element("weakness").Elements("item"))
                    {
                        character.Weaknesses.Add(element.Attribute("description").Value);
                    }

                    XElement attackElement = charNode.Element("attacks");
                    character.BaseAttack = int.Parse(attackElement.Attribute("baseAttack").Value);
                    character.Grapple = int.Parse(attackElement.Attribute("grapple").Value);

                    foreach (XElement atkRoutine in attackElement.Elements("routine"))
                    {
                        AttackRoutine routineAttacks = new AttackRoutine();
                        routineAttacks.Option = atkRoutine.Attribute("option") != null ? atkRoutine.Attribute("option").Value : "";
                        character.Attacks.Add(routineAttacks);

                        foreach (XElement element in atkRoutine.Elements("attack"))
                        {
                            Attack attack = new Attack();
                            attack.AttackType = element.Attribute("type").Value;
                            attack.Weapon = element.Attribute("weapon").Value;
                            attack.Damage = element.Attribute("damage").Value;
                            attack.Crit = element.Attribute("crit").Value;

                            routineAttacks.Attacks.Add(attack);
                        }
                    }

                    foreach (XElement element in charNode.Element("attackOptions").Elements("option"))
                    {
                        character.AttackOptions.Add(element.Attribute("description").Value);
                    }

                    foreach (XElement element in charNode.Element("specialActions").Elements("action"))
                    {
                        character.SpecialActions.Add(element.Attribute("description").Value);
                    }

                    foreach (XElement classElement in charNode.Element("spellcasting").Elements("castingClass"))
                    {
                        SpellcastingClass castingClass = new SpellcastingClass();
                        castingClass.Name = classElement.Attribute("name").Value;
                        castingClass.CasterLevel = int.Parse(classElement.Attribute("casterLevel").Value);
                        castingClass.SpellPen = int.Parse(classElement.Attribute("pen").Value);
                        castingClass.SpellFail = int.Parse(classElement.Attribute("fail").Value);
                        castingClass.PreparesSpells = classElement.Attribute("prepares").Value == "true";
                        castingClass.HasDomians = classElement.Attribute("hasDomains").Value == "true";

                        foreach (XElement spellElement in classElement.Elements("spells"))
                        {
                            int level = int.Parse(spellElement.Attribute("level").Value);
                            castingClass.SpellLevels[level].Level = level;
                            castingClass.SpellLevels[level].SpellsPerDay = int.Parse(spellElement.Attribute("spellsPerDay").Value);

                            foreach (XElement slotElement in spellElement.Elements("spell"))
                            {
                                SpellSlot slot = new SpellSlot();
                                slot.SpellName = slotElement.Attribute("name").Value;
                                slot.Attack = slotElement.Attribute("attack").Value;
                                slot.DC = slotElement.Attribute("dc").Value;
                                slot.DomainSpell = slotElement.Attribute("domain").Value == "true";
                                slot.CasterLevel = slotElement.Attribute("cl") == null ? "" : slotElement.Attribute("cl").Value;

                                castingClass.SpellLevels[level].SpellSlots.Add(slot);
                            }
                        }

                        XElement domainsElement = classElement.Element("domains");
                        castingClass.Deity = domainsElement.Attribute("deity").Value;

                        int index = 0;

                        foreach (XElement domainElement in domainsElement.Elements("domain"))
                        {
                            ClericDomain domain = new ClericDomain();
                            domain.Name = domainElement.Attribute("name").Value;
                            domain.Description = domainElement.Attribute("description").Value;

                            castingClass.Domains[index++] = domain;
                        }

                        character.SpellCastingClasses.Add(castingClass);
                    }

                    character.SpellLikeCasterLevel = int.Parse(charNode.Element("spellLike").Attribute("cl").Value);

                    foreach (XElement element in charNode.Element("spellLike").Elements("frequency"))
                    {
                        string id = element.Attribute("id").Value;

                        if (character.SpellLikeAbilities.ContainsKey(id) == false)
                            character.SpellLikeAbilities.Add(id, new List<SpellLikeAbility>());

                        foreach (XElement child in element.Elements("ability"))
                        {
                            SpellLikeAbility ability = new SpellLikeAbility();
                            ability.Name = child.Attribute("name").Value;
                            ability.Attack = child.Attribute("attack").Value;
                            ability.DC = child.Attribute("dc").Value;
                            ability.CasterLevel = child.Attribute("cl").Value;
                            ability.Description = child.Attribute("description").Value;

                            character.SpellLikeAbilities[id].Add(ability);
                        }
                    }

                    foreach (XElement levelElement in charNode.Element("spellbook").Elements("level"))
                    {
                        int level = int.Parse(levelElement.Attribute("id").Value);

                        foreach (XElement spellElement in levelElement.Elements("spell"))
                        {
                            character.Spellbook[level].Add(spellElement.Attribute("name").Value);
                        }
                    }

                    foreach (XElement element in charNode.Element("specialQualities").Elements("quality"))
                    {
                        character.SpecialQualities.Add(element.Attribute("description").Value);
                    }

                    foreach (XElement element in charNode.Element("feats").Elements("feat"))
                    {
                        Feat feat = new Feat();
                        feat.Name = element.Attribute("description").Value;
                        feat.BonusFeat = element.Attribute("bonus").Value == "true";

                        character.Feats.Add(feat);
                    }

                    foreach (XElement element in charNode.Element("skills").Elements("skill"))
                    {
                        Skill skill = new Skill();
                        skill.Name = element.Attribute("name").Value;
                        skill.Modifer = int.Parse(element.Attribute("total").Value);

                        character.Skills.Add(skill);
                    }

                    foreach (XElement element in charNode.Element("possessions").Elements("item"))
                    {
                        Possession item = new Possession();
                        item.Name = element.Attribute("name").Value;
                        item.CombatGear = element.Attribute("combat").Value == "true";
                        item.MagicItem = element.Attribute("magic").Value == "true";

                        character.Possessions.Add(item);
                    }

                    foreach (XElement element in charNode.Element("abilityDescriptions").Elements("ability"))
                    {
                        AbilityDefinition abilityDefinitions = new AbilityDefinition();
                        abilityDefinitions.Name = element.Attribute("name").Value;
                        abilityDefinitions.Type = element.Attribute("type").Value;
                        abilityDefinitions.Description = element.Value;

                        character.AbilityDescriptions.Add(abilityDefinitions);
                    }

                    characterList.Add(character);
                }

                characters = characterList;
                listViewCharacters.Items.Clear();

                foreach (Character character in characters)
                {
                    ListViewItem item = new ListViewItem();
                    item.Text = character.Name;
                    item.Group = character.IsMonster ? listViewCharacters.Groups[1] : listViewCharacters.Groups[0];
                    item.ImageKey = character.IsMonster ? "Monster" : "NPC";
                    item.Tag = character;

                    listViewCharacters.Items.Add(item);
                }

                if (characters.Count > 0)
                {
                    listViewCharacters.Items[0].Selected = true;
                    activeCharacter = listViewCharacters.SelectedItems[0].Tag as Character;

                    LoadCharacter();
                }
                else
                {
                    activeCharacter = null;
                }

                isDirty = false;

                this.filename = filename;
                Text = $"{Path.GetFileNameWithoutExtension(filename)} - {WindowTitle}";
            }
            catch (Exception ex)
            {
                TaskDialogMessageBox.Show(this, "Encountered a problem while opening the file.", ex.Message, "Open File", StandardButtons.Close, TaskDialogIcon.Error);
            }
        }

        private void DoOpenFile()
        {
            ValidateChildren();

            if (isDirty)
            {
                TaskDialogButton result = TaskDialogMessageBox.Show(this, $"Do you wish to save changes to {filename}?", "", "New File", StandardButtons.YesNoCancel, TaskDialogIcon.Warning, MessageBoxDefaultButton.Button3);

                if (result == TaskDialogButton.Cancel)
                {
                    return;
                }
                else if (result == TaskDialogButton.Yes)
                {
                    if (!SaveFile())
                    {
                        return;
                    }
                }
            }

            using (OpenFileDialog dlog = new OpenFileDialog())
            {
                dlog.Filter = "NPC stat blocks|*.npc";
                dlog.DefaultExt = "npc";
                dlog.AddExtension = true;
                dlog.Title = "Open Stat Block File";

                if (dlog.ShowDialog() != DialogResult.OK)
                    return;

                OpenFile(dlog.FileName);
            }
        }

        private void DoNewFile()
        {
            ValidateChildren();

            if (isDirty)
            {
                string file = filename == "" ? "Untitled" : Path.GetFileNameWithoutExtension(filename);

                TaskDialogButton result = TaskDialogMessageBox.Show(this, $"Do you wish to save changes to {file}?", "", "New File", StandardButtons.YesNoCancel, TaskDialogIcon.Warning, MessageBoxDefaultButton.Button3);

                if (result == TaskDialogButton.Cancel)
                {
                    return;
                }
                else if (result == TaskDialogButton.Yes)
                {
                    if (!SaveFile())
                        return;
                }
            }

            filename = "";

            Text = $"Untitled - {WindowTitle}";
            tabControlStats.Visible = false;
            listViewCharacters.Items.Clear();

            characters.Clear();
            AddCharacter();

            isDirty = false;
        }

        private XElement GetCharacterNode(Character character)
        {
            XElement root = new XElement("character");
            root.SetAttributeValue("monster", character.IsMonster ? "yes" : "no");
            root.SetAttributeValue("name", character.Name);
            root.SetAttributeValue("cr", character.CR);
            root.SetAttributeValue("race", character.Race);
            root.SetAttributeValue("class", character.ClassLevel);
            root.SetAttributeValue("align", character.Alignment);
            root.SetAttributeValue("size", character.Size);
            root.SetAttributeValue("type", character.CreatureType);
            root.SetAttributeValue("subtype", character.CreatureSubtype);
            root.SetAttributeValue("init", character.Init);
            root.SetAttributeValue("listen", character.Listen);
            root.SetAttributeValue("spot", character.Spot);
            root.SetAttributeValue("hp", character.HP);
            root.SetAttributeValue("hd", character.HD);
            root.SetAttributeValue("sr", character.SR);
            root.SetAttributeValue("speed", character.Speed);
            root.SetAttributeValue("space", character.Space);
            root.SetAttributeValue("reach", character.Reach);

            root.Add(GetAbilityScoreElement(character));
            root.Add(GetSavesElement(character));
            root.Add(GetSensesElement(character));
            root.Add(GetAurasElement(character));
            root.Add(GetLanguagesElement(character));
            root.Add(GetACElement(character));
            root.Add(GetDRElement(character));
            root.Add(GetDamageElement(character));
            root.Add(GetImmuneElement(character));
            root.Add(GetWeaknessElement(character));
            root.Add(GetAttacksElement(character));
            root.Add(GetAttackOptionsElement(character));
            root.Add(GetSpecialActionsElement(character));
            root.Add(GetSpellcastingElement(character));
            root.Add(GetSpellLikeElement(character));
            root.Add(GetSpellBookElement(character));
            root.Add(GetSpellQualitiesElement(character));
            root.Add(GetFeatsElement(character));
            root.Add(GetSkillsElement(character));
            root.Add(GetPossessionsElement(character));
            root.Add(GetAbilityDescriptionsElement(character));

            return root;
        }

        private XElement GetAbilityDescriptionsElement(Character character)
        {
            XElement element = new XElement("abilityDescriptions");

            foreach (AbilityDefinition ability in character.AbilityDescriptions)
            {
                XElement child = new XElement("ability");
                child.SetAttributeValue("name", ability.Name);
                child.SetAttributeValue("type", ability.Type);
                child.Value = ability.Description;

                element.Add(child);
            }

            return element;
        }

        private XElement GetSensesElement(Character character)
        {
            XElement senses = new XElement("senses");

            foreach (Quality s in character.Senses)
            {
                XElement sense = new XElement("sense");
                sense.SetAttributeValue("quality", s.Name);
                sense.SetAttributeValue("magical", s.Magical);

                senses.Add(sense);
            }

            return senses;
        }

        private XElement GetAurasElement(Character character)
        {
            XElement auras = new XElement("auras");

            foreach (Aura a in character.Auras)
            {
                XElement aura = new XElement("aura");
                aura.SetAttributeValue("quality", a.Name);
                aura.SetAttributeValue("description", a.Description);
                aura.SetAttributeValue("magical", a.Magical);

                auras.Add(aura);
            }

            return auras;
        }

        private XElement GetLanguagesElement(Character character)
        {
            XElement languages = new XElement("languages");

            foreach (Quality l in character.Languages)
            {
                XElement language = new XElement("language");
                language.SetAttributeValue("name", l.Name);
                language.SetAttributeValue("magical", l.Magical);

                languages.Add(language);
            }

            return languages;
        }

        private XElement GetAbilityScoreElement(Character character)
        {
            XElement abilityScores = new XElement("abilityScores");
            XElement strScore = new XElement("str");
            XElement dexScore = new XElement("dex");
            XElement conScore = new XElement("con");
            XElement intScore = new XElement("int");
            XElement wisScore = new XElement("wis");
            XElement chaScore = new XElement("cha");

            strScore.SetAttributeValue("value", character.Str.Value);
            strScore.SetAttributeValue("enabled", character.Str.Enabled);

            dexScore.SetAttributeValue("value", character.Dex.Value);
            dexScore.SetAttributeValue("enabled", character.Dex.Enabled);

            conScore.SetAttributeValue("value", character.Con.Value);
            conScore.SetAttributeValue("enabled", character.Con.Enabled);

            intScore.SetAttributeValue("value", character.Int.Value);
            intScore.SetAttributeValue("enabled", character.Int.Enabled);

            wisScore.SetAttributeValue("value", character.Wis.Value);
            wisScore.SetAttributeValue("enabled", character.Wis.Enabled);

            chaScore.SetAttributeValue("value", character.Cha.Value);
            chaScore.SetAttributeValue("enabled", character.Cha.Enabled);

            abilityScores.Add(strScore);
            abilityScores.Add(dexScore);
            abilityScores.Add(conScore);
            abilityScores.Add(intScore);
            abilityScores.Add(wisScore);
            abilityScores.Add(chaScore);

            return abilityScores;
        }

        private XElement GetSavesElement(Character character)
        {
            XElement saves = new XElement("saves");
            saves.SetAttributeValue("fort", character.Fort);
            saves.SetAttributeValue("ref", character.Ref);
            saves.SetAttributeValue("will", character.Will);

            return saves;
        }

        private XElement GetACElement(Character character)
        {
            XElement ac = new XElement("ac");
            ac.SetAttributeValue("total", character.AC);
            ac.SetAttributeValue("touch", character.TouchAC);
            ac.SetAttributeValue("flatfoot", character.FlatFootAC);

            XElement acMods = new XElement("modifers");
            ac.Add(acMods);

            foreach (string modifier in character.ACModifiers)
            {
                XElement modifer = new XElement("modifer");
                modifer.SetAttributeValue("description", modifier);

                acMods.Add(modifer);
            }

            return ac;
        }

        private XElement GetDRElement(Character character)
        {
            XElement dr = new XElement("dr");

            foreach (DRItem item in character.DamageResistance)
            {
                XElement element = new XElement("item");
                element.SetAttributeValue("type", item.DamageType);
                element.SetAttributeValue("amount", item.Amount);

                dr.Add(element);
            }

            return dr;
        }

        private XElement GetDamageElement(Character character)
        {
            XElement damage = new XElement("damage");

            foreach (string item in character.DamageQualities)
            {
                XElement quality = new XElement("quality");
                quality.SetAttributeValue("description", item);

                damage.Add(quality);
            }

            return damage;
        }

        private XElement GetImmuneElement(Character character)
        {
            XElement immune = new XElement("immune");

            foreach (Immunity immunity in character.Immunities)
            {
                XElement item = new XElement("item");
                item.SetAttributeValue("type", immunity.ImmunityType);
                item.SetAttributeValue("quality", immunity.Quality);

                immune.Add(item);
            }

            return immune;
        }

        private XElement GetWeaknessElement(Character character)
        {
            XElement weakness = new XElement("weakness");

            foreach (string w in character.Weaknesses)
            {
                XElement item = new XElement("item");
                item.SetAttributeValue("description", w);

                weakness.Add(item);
            }

            return weakness;
        }

        private XElement GetAttacksElement(Character character)
        {
            XElement attacks = new XElement("attacks");
            attacks.SetAttributeValue("baseAttack", character.BaseAttack);
            attacks.SetAttributeValue("grapple", character.Grapple);

            foreach (var a in character.Attacks)
            {
                XElement routine = new XElement("routine");
                routine.SetAttributeValue("option", a.Option);

                attacks.Add(routine);

                foreach (Attack atk in a.Attacks)
                {
                    XElement attack = new XElement("attack");
                    attack.SetAttributeValue("type", atk.AttackType);
                    attack.SetAttributeValue("weapon", atk.Weapon);
                    attack.SetAttributeValue("damage", atk.Damage);
                    attack.SetAttributeValue("crit", atk.Crit);

                    routine.Add(attack);
                }
            }

            return attacks;
        }

        private XElement GetAttackOptionsElement(Character character)
        {
            XElement attackOptions = new XElement("attackOptions");

            foreach (string item in character.AttackOptions)
            {
                XElement option = new XElement("option");
                option.SetAttributeValue("description", item);

                attackOptions.Add(option);
            }

            return attackOptions;
        }

        private XElement GetSpecialActionsElement(Character character)
        {
            XElement specialActions = new XElement("specialActions");

            foreach (string a in character.SpecialActions)
            {
                XElement action = new XElement("action");
                action.SetAttributeValue("description", a);

                specialActions.Add(action);
            }

            return specialActions;
        }

        private XElement GetSpellcastingElement(Character character)
        {
            XElement spellcasting = new XElement("spellcasting");

            foreach (var c in character.SpellCastingClasses)
            {
                XElement castingClass = new XElement("castingClass");
                castingClass.SetAttributeValue("name", c.Name);
                castingClass.SetAttributeValue("casterLevel", c.CasterLevel);
                castingClass.SetAttributeValue("pen", c.SpellPen);
                castingClass.SetAttributeValue("fail", c.SpellPen);
                castingClass.SetAttributeValue("prepares", c.PreparesSpells);
                castingClass.SetAttributeValue("hasDomains", c.HasDomians);

                foreach (var level in c.SpellLevels)
                {
                    XElement spells = new XElement("spells");
                    spells.SetAttributeValue("level", level.Level);
                    spells.SetAttributeValue("spellsPerDay", level.SpellsPerDay);

                    foreach (SpellSlot slot in level.SpellSlots)
                    {
                        XElement spell = new XElement("spell");
                        spell.SetAttributeValue("name", slot.SpellName);
                        spell.SetAttributeValue("attack", slot.Attack);
                        spell.SetAttributeValue("dc", slot.DC);
                        spell.SetAttributeValue("domain", slot.DomainSpell);
                        spell.SetAttributeValue("cl", slot.CasterLevel);

                        spells.Add(spell);
                    }

                    castingClass.Add(spells);
                }

                XElement domains = new XElement("domains");
                domains.SetAttributeValue("deity", c.Deity);

                castingClass.Add(domains);

                foreach (var d in c.Domains)
                {
                    XElement domain = new XElement("domain");
                    domain.SetAttributeValue("name", d.Name);
                    domain.SetAttributeValue("description", d.Description);

                    domains.Add(domain);
                }

                spellcasting.Add(castingClass);
            }

            return spellcasting;
        }

        private XElement GetSpellLikeElement(Character character)
        {
            XElement spellLike = new XElement("spellLike");
            spellLike.SetAttributeValue("cl", character.SpellLikeCasterLevel);

            foreach (var item in character.SpellLikeAbilities)
            {
                XElement frequency = new XElement("frequency");
                frequency.SetAttributeValue("id", item.Key);

                foreach (var sa in item.Value)
                {
                    XElement ability = new XElement("ability");
                    ability.SetAttributeValue("name", sa.Name);
                    ability.SetAttributeValue("attack", sa.Attack);
                    ability.SetAttributeValue("dc", sa.DC);
                    ability.SetAttributeValue("cl", sa.CasterLevel);
                    ability.SetAttributeValue("description", sa.Description);

                    frequency.Add(ability);
                }

                spellLike.Add(frequency);
            }

            return spellLike;
        }

        private XElement GetSpellBookElement(Character character)
        {
            XElement spellbook = new XElement("spellbook");

            for (int i = 0; i < 10; i++)
            {
                XElement level = new XElement("level");
                level.SetAttributeValue("id", i);

                spellbook.Add(level);

                foreach (string slot in character.Spellbook[i])
                {
                    XElement spell = new XElement("spell");
                    spell.SetAttributeValue("name", slot);

                    level.Add(spell);
                }
            }

            return spellbook;
        }

        private XElement GetSpellQualitiesElement(Character character)
        {
            XElement specialQualities = new XElement("specialQualities");

            foreach (string sq in character.SpecialQualities)
            {
                XElement quality = new XElement("quality");
                quality.SetAttributeValue("description", sq);

                specialQualities.Add(quality);
            }

            return specialQualities;
        }

        private XElement GetFeatsElement(Character character)
        {
            XElement feats = new XElement("feats");

            foreach (Feat f in character.Feats)
            {
                XElement feat = new XElement("feat");
                feat.SetAttributeValue("description", f.Name);
                feat.SetAttributeValue("bonus", f.BonusFeat);

                feats.Add(feat);
            }

            return feats;
        }

        private XElement GetSkillsElement(Character character)
        {
            XElement skills = new XElement("skills");

            foreach (Skill s in character.Skills)
            {
                XElement skill = new XElement("skill");
                skill.SetAttributeValue("name", s.Name);
                skill.SetAttributeValue("total", s.Modifer);

                skills.Add(skill);
            }

            return skills;
        }

        private XElement GetPossessionsElement(Character character)
        {
            XElement possessions = new XElement("possessions");

            foreach (Possession possession in character.Possessions)
            {
                XElement item = new XElement("item");
                item.SetAttributeValue("name", possession.Name);
                item.SetAttributeValue("combat", possession.CombatGear);
                item.SetAttributeValue("magic", possession.MagicItem);

                possessions.Add(item);
            }

            return possessions;
        }

        private void LoadCharacter()
        {
            if (activeCharacter is null)
            {
                tabControlStats.Visible = false;
                return;
            }

            tabControlStats.Visible = true;
            //tabControlStats.SelectedIndex = 0;

            loading = true;

            // Encounter tab
            textBoxName.Text = activeCharacter.Name;
            textBoxCR.Text = activeCharacter.CR;
            checkBoxMonster.Checked = activeCharacter.IsMonster;
            textBoxRace.Text = activeCharacter.Race;
            textBoxClass.Text = activeCharacter.ClassLevel;
            comboBoxAlignment.SelectedIndex = alignments.IndexOf(activeCharacter.Alignment);
            comboBoxSize.SelectedIndex = (int)activeCharacter.Size;
            comboBoxType.SelectedIndex = creatureTypes.IndexOf(activeCharacter.CreatureType);
            comboBoxSubtype.Text = activeCharacter.CreatureSubtype;
            upDownInit.Value = activeCharacter.Init;
            upDownListen.Value = activeCharacter.Listen;
            upDownSpot.Value = activeCharacter.Spot;

            // Defense tab
            upDownAC.Value = activeCharacter.AC;
            upDownTouchAC.Value = activeCharacter.TouchAC;
            upDownFlatFootAC.Value = activeCharacter.FlatFootAC;
            upDownHP.Value = activeCharacter.HP;
            upDownHD.Value = activeCharacter.HD;
            upDownSR.Value = activeCharacter.SR;
            upDownFort.Value = activeCharacter.Fort;
            upDownWill.Value = activeCharacter.Will;
            upDownRef.Value = activeCharacter.Ref;

            // Offense tab
            textBoxSpeed.Text = activeCharacter.Speed;
            upDownBaseAttack.Value = activeCharacter.BaseAttack;
            upDownGrapple.Value = activeCharacter.Grapple;
            comboBoxSpace.SelectedIndex = comboBoxSpace.FindString(activeCharacter.Space);
            comboBoxReach.SelectedIndex = comboBoxReach.FindString(activeCharacter.Reach);

            comboBoxAtkRoutine.Items.Clear();

            for (int i = 0; i < activeCharacter.Attacks.Count; i++)
            {
                comboBoxAtkRoutine.Items.Add((i + 1).ToString());
            }

            comboBoxAtkRoutine.SelectedIndex = 0;


            // Spellcasting tab
            upDownSACasterLevel.Value = activeCharacter.SpellLikeCasterLevel;

            // Spellbook tab
            comboBoxSpellbookLevel.SelectedIndex = 0;

            // Abilities Tab
            upDownStr.Value = activeCharacter.Str.Value;
            upDownDex.Value = activeCharacter.Dex.Value;
            upDownCon.Value = activeCharacter.Con.Value;
            upDownInt.Value = activeCharacter.Int.Value;
            upDownWis.Value = activeCharacter.Wis.Value;
            upDownCha.Value = activeCharacter.Cha.Value;

            checkBoxStr.Checked = activeCharacter.Str.Enabled;
            checkBoxDex.Checked = activeCharacter.Dex.Enabled;
            checkBoxCon.Checked = activeCharacter.Con.Enabled;
            checkBoxInt.Checked = activeCharacter.Int.Enabled;
            checkBoxWis.Checked = activeCharacter.Wis.Enabled;
            checkBoxCha.Checked = activeCharacter.Cha.Enabled;

            PopulateSenses();
            PopulateAuras();
            PopulateLanguages();

            PopulateConditionalACMods();
            PopulateDR();
            PopulateDamageQualities();
            PopulateImmunities();
            PopulateWeakness();

            PopulateAttacks();
            PopulateAttackOptions();
            PopulateSpecialActions();

            PopulateFrequencyList();
            PopulateSpellLikeAbilities();
            PopulateSpellCasting();
            PopulateSpellbook();

            PopulateSpecialQualities();
            PopulateFeats();
            PopulateSkills();

            //Possessions tab
            PopulatePossessions();

            //Special ability tab
            PopulateSpecialAbilities();

            loading = false;
        }

        private void PopulateSpecialAbilities()
        {
            loading = true;

            dataGridViewSADefs.Rows.Clear();

            foreach (AbilityDefinition ability in activeCharacter.AbilityDescriptions)
            {
                DataGridViewRow row = new DataGridViewRow();

                row.CreateCells(dataGridViewSADefs);
                row.Cells[0].Value = ability.Name;
                row.Cells[1].Value = ability.Type;
                row.Cells[2].Value = ability.Description;

                dataGridViewSADefs.Rows.Add(row);

                loading = false;
            }
        }

        private void PopulateSenses()
        {
            loading = true;

            dataGridViewSenses.Rows.Clear();

            foreach (Quality sense in activeCharacter.Senses)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewSenses);
                row.Cells[0].Value = sense.Name;
                row.Cells[1].Value = sense.Magical;

                dataGridViewSenses.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateAuras()
        {
            loading = true;

            dataGridViewAura.Rows.Clear();

            foreach (Aura aura in activeCharacter.Auras)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewAura);
                row.Cells[0].Value = aura.Name;
                row.Cells[1].Value = aura.Description;
                row.Cells[2].Value = aura.Magical;

                dataGridViewAura.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateLanguages()
        {
            loading = true;

            dataGridViewLanguages.Rows.Clear();

            foreach (Quality language in activeCharacter.Languages)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewLanguages);
                row.Cells[0].Value = language.Name;
                row.Cells[1].Value = language.Magical;

                dataGridViewLanguages.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateConditionalACMods()
        {
            loading = true;

            dataGridViewConditionalAC.Rows.Clear();

            foreach (string modifer in activeCharacter.ACModifiers)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewConditionalAC);
                row.Cells[0].Value = modifer;

                dataGridViewConditionalAC.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateDR()
        {
            loading = true;

            dataGridViewDR.Rows.Clear();

            foreach (DRItem dr in activeCharacter.DamageResistance)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewDR);
                row.Cells[0].Value = dr.DamageType;
                row.Cells[1].Value = dr.Amount.ToString();

                dataGridViewDR.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateDamageQualities()
        {
            loading = true;

            dataGridViewDamageQualities.Rows.Clear();

            foreach (string quality in activeCharacter.DamageQualities)
            {
                dataGridViewDamageQualities.Rows.Clear();

                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewDamageQualities);
                row.Cells[0].Value = quality;

                dataGridViewDamageQualities.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateImmunities()
        {
            loading = true;

            dataGridViewImmune.Rows.Clear();

            foreach (Immunity immunity in activeCharacter.Immunities)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewImmune);
                row.Cells[0].Value = immunity.ImmunityType;
                row.Cells[1].Value = immunity.Quality;

                dataGridViewImmune.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateWeakness()
        {
            loading = true;

            dataGridViewWeakness.Rows.Clear();

            foreach (string weakness in activeCharacter.Weaknesses)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewWeakness);
                row.Cells[0].Value = weakness;

                dataGridViewWeakness.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateAttacks()
        {
            loading = true;

            dataGridViewAttacks.Rows.Clear();
            AttackRoutine routine = activeCharacter.Attacks[comboBoxAtkRoutine.SelectedIndex];

            foreach (Attack attack in routine.Attacks)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewAttacks);
                row.Cells[0].Value = attack.AttackType;
                row.Cells[1].Value = attack.Weapon;
                row.Cells[2].Value = attack.Damage;
                row.Cells[3].Value = attack.Crit;

                dataGridViewAttacks.Rows.Add(row);
            }

            textBoxRoutineOption.Text = routine.Option;

            loading = false;
        }

        private void PopulateAttackOptions()
        {
            loading = true;

            dataGridViewAttackOptions.Rows.Clear();

            foreach (string option in activeCharacter.AttackOptions)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewAttackOptions);
                row.Cells[0].Value = option;

                dataGridViewAttackOptions.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateSpecialActions()
        {
            loading = true;

            dataGridViewSpecialActions.Rows.Clear();

            foreach (string action in activeCharacter.SpecialActions)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewSpecialActions);
                row.Cells[0].Value = action;

                dataGridViewSpecialActions.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateSpellLikeAbilities()
        {
            loading = true;

            dataGridViewSpellLike.Rows.Clear();

            foreach (SpellLikeAbility ability in activeCharacter.SpellLikeAbilities[comboBoxFrequency.SelectedItem.ToString()])
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewSpellLike);
                row.Cells[0].Value = ability.Name;
                row.Cells[1].Value = ability.Description;
                row.Cells[2].Value = ability.Attack;
                row.Cells[3].Value = ability.DC;
                row.Cells[4].Value = ability.CasterLevel;

                dataGridViewSpellLike.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateSpellCasting()
        {
            loading = true;

            comboBoxCastingClass.Items.Clear();

            foreach (var castingClass in activeCharacter.SpellCastingClasses)
            {
                comboBoxCastingClass.Items.Add(castingClass.Name);
            }

            if (comboBoxCastingClass.Items.Count > 0)
            {
                comboBoxCastingClass.SelectedIndex = 0;
                ShowCastingLinks(true);
            }
            else
            {
                ShowCastingLinks(false);
            }

            loading = true;
        }

        private void PopulateSpellCastingClass(SpellcastingClass castingClass)
        {
            loading = true;

            upDownCasterLevel.Value = castingClass.CasterLevel;
            upDownSpellPen.Value = castingClass.SpellPen;
            upDownSpellFail.Value = castingClass.SpellFail;

            checkBoxPreparesSpells.Checked = castingClass.PreparesSpells;
            checkBoxDomains.Checked = castingClass.HasDomians;

            comboBoxSpellLevel.SelectedIndex = 0;
            textBoxDeity.Text = castingClass.Deity;

            PopulateSpells(castingClass, comboBoxSpellLevel.SelectedIndex);
            PopulateClericDomains(castingClass);

            loading = false;
        }

        private void PopulateSpells(SpellcastingClass spellcastingClass, int level)
        {
            loading = true;

            dataGridViewSpells.Rows.Clear();

            foreach (SpellSlot spell in spellcastingClass.SpellLevels[level].SpellSlots)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewSpells);
                row.Cells[0].Value = spell.SpellName;
                row.Cells[1].Value = spell.Attack;
                row.Cells[2].Value = spell.DC;
                row.Cells[3].Value = spell.CasterLevel;
                row.Cells[4].Value = spell.DomainSpell;

                dataGridViewSpells.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateClericDomains(SpellcastingClass castingClass)
        {
            loading = true;

            textBoxDeity.Text = castingClass.Deity;
            dataGridViewDomains.Rows.Clear();

            foreach (ClericDomain domain in castingClass.Domains)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewDomains);
                row.Cells[0].Value = domain.Name;
                row.Cells[1].Value = domain.Description;

                dataGridViewDomains.Rows.Add(row);
            }

            while (dataGridViewDomains.Rows.Count < 2)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewDomains);

                dataGridViewDomains.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateSpellbook()
        {
            loading = true;

            dataGridViewSpellbook.Rows.Clear();

            foreach (string spell in activeCharacter.Spellbook[comboBoxSpellbookLevel.SelectedIndex])
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewSpellbook);
                row.Cells[0].Value = spell;

                dataGridViewSpellbook.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateSpecialQualities()
        {
            loading = true;

            dataGridViewSpecialQualities.Rows.Clear();

            foreach (string quality in activeCharacter.SpecialQualities)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewSpecialQualities);
                row.Cells[0].Value = quality;

                dataGridViewSpecialQualities.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateFeats()
        {
            loading = true;

            dataGridViewFeats.Rows.Clear();

            foreach (Feat feat in activeCharacter.Feats)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewFeats);
                row.Cells[0].Value = feat.Name;
                row.Cells[1].Value = feat.BonusFeat;

                dataGridViewFeats.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulateSkills()
        {
            loading = true;

            dataGridViewSkills.Rows.Clear();

            foreach (Skill skill in activeCharacter.Skills)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewSkills);
                row.Cells[0].Value = skill.Name;
                row.Cells[1].Value = skill.Modifer.ToString();

                dataGridViewSkills.Rows.Add(row);
            }

            loading = false;
        }

        private void PopulatePossessions()
        {
            loading = true;

            dataGridViewPossessions.Rows.Clear();

            foreach (Possession item in activeCharacter.Possessions)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewPossessions);

                row.Cells[0].Value = item.Name;
                row.Cells[1].Value = item.CombatGear;
                row.Cells[2].Value = item.MagicItem;

                dataGridViewPossessions.Rows.Add(row);
            }

            loading = false;
        }

        private void LoadConfiguration()
        {
            XDocument doc = XDocument.Load("d20config.xml");
            XElement? root = doc.Element("configuration");

            foreach (XElement element in root.Element("alignments").Elements("alignment"))
            {
                alignments.Add(element.Value);
            }

            foreach (XElement element in root.Element("sizes").Elements("size"))
            {
                sizes.Add(element.Value);
            }

            foreach (XElement element in root.Element("types").Elements("type"))
            {
                creatureTypes.Add(element.Value);
            }

            foreach (XElement element in root.Element("subtypes").Elements("subtype"))
            {
                creatureSubtypes.Add(element.Value);
            }

            foreach (XElement element in root.Element("conditionalAC").Elements("modifier"))
            {
                conditionalACItems.Add(element.Value);
            }

            foreach (XElement element in root.Element("senses").Elements("sense"))
            {
                senses.Add(element.Value);
            }

            foreach (XElement element in root.Element("languages").Elements("language"))
            {
                languages.Add(element.Value);
            }

            foreach (XElement element in root.Element("energyTypes").Elements("energyType"))
            {
                energyTypes.Add(element.Value);
            }

            foreach (XElement element in root.Element("tooltips").Elements("tooltip"))
            {
                toolTips.Add(element.Attribute("id").Value, element.Value.Trim());
            }
        }

        private void AddCharacter()
        {
            Character character = new Character();
            character.SpellLikeAbilities.Add("At will", new List<SpellLikeAbility>());
            character.Attacks.Add(new AttackRoutine());

            ListViewItem item = new ListViewItem();
            item.Text = character.Name;
            item.Selected = true;
            item.Group = listViewCharacters.Groups[0];
            item.Tag = character;
            item.ImageKey = "NPC";

            listViewCharacters.Items.Add(item);

            activeCharacter = character;
            characters.Add(character);

            LoadCharacter();

            tabControlStats.SelectedIndex = 0;
            isDirty = true;
        }

        private void RemoveCharacter()
        {
            if (listViewCharacters.SelectedIndices.Count == 0)
            {
                TaskDialogMessageBox.Show(this, "Please select a character to remove.");
                return;
            }

            characters.RemoveAt(listViewCharacters.SelectedIndices[0]);
            listViewCharacters.Items.RemoveAt(listViewCharacters.SelectedIndices[0]);
        }

        private void LoadCellAutoComplete(Control editControl, string[] items)
        {
            DataGridViewTextBoxEditingControl ctrl = editControl as DataGridViewTextBoxEditingControl;

            ctrl.AutoCompleteCustomSource.AddRange(items);
            ctrl.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            ctrl.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        private void listViewCharacters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewCharacters.SelectedIndices.Count > 0)
            {
                activeCharacter = listViewCharacters.SelectedItems[0].Tag as Character;
                LoadCharacter();

                tabControlStats.Visible = true;
            }
            else
            {
                activeCharacter = null;
                tabControlStats.Visible = false;
            }
        }

        private void ShowCastingLinks(bool show)
        {
            linkLabelEditSpellClass.Visible = show;
            linkLabelRemoveSpellClass.Visible = show;
            panelSpellClass.Visible = show;
        }

        private void GenerateStatBlock()
        {
            if (activeCharacter == null)
            {
                TaskDialogMessageBox.Show(this, "Please select a character.");
                return;
            }

            string html = File.ReadAllText("statblock.html");
            html = html.Replace("[Name]", activeCharacter.Name);
            html = html.Replace("[CR]", activeCharacter.CR != "" ? activeCharacter.CR : HtmlEntities.EmDash);

            if (activeCharacter.Race != "" || activeCharacter.ClassLevel != "")
                html = html.Replace("[raceClassLevel]", $"{activeCharacter.Race} {activeCharacter.ClassLevel} <br />");
            else
                html = html.Replace("[raceClassLevel]", "");

            html = html.Replace("[AL]", activeCharacter.Alignment);
            html = html.Replace("[size]", activeCharacter.Size.ToString());

            if (activeCharacter.CreatureSubtype != "")
                html = html.Replace("[type]", $"{activeCharacter.CreatureType.ToLower()} ({activeCharacter.CreatureSubtype.ToLower()})");
            else
                html = html.Replace("[type]", activeCharacter.CreatureType.ToLower());

            html = html.Replace("[init]", $"{activeCharacter.Init:+0;-0}");
            html = html.Replace("[senses]", GetSensesHtml(activeCharacter));
            html = html.Replace("[listen]", $"{activeCharacter.Listen:+0;-0}");
            html = html.Replace("[spot]", $"{activeCharacter.Spot:+0;-0}");
            html = html.Replace("[aura]", GetAurasHtml(activeCharacter));
            html = html.Replace("[languages]", GetLanguagesHtml(activeCharacter));
            html = html.Replace("[AC]", activeCharacter.AC.ToString());
            html = html.Replace("[touch]", activeCharacter.TouchAC.ToString());
            html = html.Replace("[flatFoot]", activeCharacter.FlatFootAC.ToString());
            html = html.Replace("[acModifers]", GetACModsHtml(activeCharacter));
            html = html.Replace("[hp]", activeCharacter.HP.ToString());
            html = html.Replace("[hd]", activeCharacter.HD.ToString());
            html = html.Replace("[damageQuality]", GetDamageQualityHtml(activeCharacter));
            html = html.Replace("[immune]", GetImmuneHtml(activeCharacter));
            html = html.Replace("[resist]", GetResistHtml(activeCharacter));
            html = html.Replace("[fort]", $"{activeCharacter.Fort:+0;-0}");
            html = html.Replace("[ref]", $"{activeCharacter.Ref:+0;-0}");
            html = html.Replace("[will]", $"{activeCharacter.Will:+0;-0}");
            html = html.Replace("[weakness]", GetWeaknessHtml(activeCharacter));
            html = html.Replace("[speed]", activeCharacter.Speed);
            html = html.Replace("[attacks]", GetAttacksHtml(activeCharacter));
            html = html.Replace("[space]", activeCharacter.Space);
            html = html.Replace("[reach]", activeCharacter.Reach);
            html = html.Replace("[baseAtk]", $"{activeCharacter.BaseAttack:+0;-0}");
            html = html.Replace("[grp]", $"{activeCharacter.Grapple:+0;-0}");
            html = html.Replace("[attackOptions]", GetAttackOptionsHtml(activeCharacter));
            html = html.Replace("[specialActions]", GetSpecialActionsHtml(activeCharacter));
            html = html.Replace("[combatGear]", GetCombatGearHtml(activeCharacter));
            html = html.Replace("[spells]", GetSpellcastingHtml(activeCharacter));
            html = html.Replace("[SA]", GetSpellLikeHtml(activeCharacter));
            html = html.Replace("[str]", activeCharacter.Str.Enabled ? activeCharacter.Str.Value.ToString() : HtmlEntities.EmDash);
            html = html.Replace("[dex]", activeCharacter.Dex.Enabled ? activeCharacter.Dex.Value.ToString() : HtmlEntities.EmDash);
            html = html.Replace("[con]", activeCharacter.Con.Enabled ? activeCharacter.Con.Value.ToString() : HtmlEntities.EmDash);
            html = html.Replace("[int]", activeCharacter.Int.Enabled ? activeCharacter.Int.Value.ToString() : HtmlEntities.EmDash);
            html = html.Replace("[wis]", activeCharacter.Wis.Enabled ? activeCharacter.Wis.Value.ToString() : HtmlEntities.EmDash);
            html = html.Replace("[cha]", activeCharacter.Cha.Enabled ? activeCharacter.Cha.Value.ToString() : HtmlEntities.EmDash);
            html = html.Replace("[SQ]", GetSpecialQualityHtml(activeCharacter));
            html = html.Replace("[feats]", GetFeatsHtml(activeCharacter));
            html = html.Replace("[skills]", GetSkillsHtml(activeCharacter));
            html = html.Replace("[possessions]", GetPossessionsHtml(activeCharacter));
            html = html.Replace("[spellbook]", GetSpellBookHtml(activeCharacter));
            html = html + GetAbilityDefinitionsHtml(activeCharacter);

            StatBlockWindow dlog = new StatBlockWindow(html, activeCharacter.Name);
            dlog.Show();
        }

        private string GetAbilityDefinitionsHtml(Character character)
        {
            if (character.AbilityDescriptions.Count == 0)
                return "";

            StringBuilder html = new StringBuilder();
            html.Append("<hr />");

            foreach (AbilityDefinition ability in character.AbilityDescriptions)
            {
                html.Append($"<p><b>{HttpUtility.HtmlEncode(ability.Name)} ({ability.Type})</b> {HttpUtility.HtmlEncode(ability.Description).Replace("\n", "<br />")}</p>");
            }

            return html.ToString();
        }

        private string GetSensesHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;

            if (character.Senses.Count > 0)
            {
                html.Append("<b>Senses </b>");

                foreach (var item in character.Senses)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    if (item.Magical)
                    {
                        html.Append($"<i>");
                    }

                    html.Append(HttpUtility.HtmlEncode(item.Name));

                    if (item.Magical)
                    {
                        html.Append("</i>");
                    }

                    addComma = true;
                }

                if (html.Length > 0)
                {
                    html.Append("; ");
                }
            }

            return html.ToString();
        }

        private string GetAurasHtml(Character character)
        {
            if (character.Auras.Count == 0)
                return "";

            StringBuilder html = new StringBuilder();
            bool addComma = false;
            html.Append("<b>Aura</b>&nbsp;");

            foreach (var item in character.Auras)
            {
                if (addComma)
                {
                    html.Append(", ");
                }

                if (item.Magical)
                {
                    html.Append("<i>");
                }

                html.Append(HttpUtility.HtmlEncode($"{item.Name} ({item.Description})"));

                if (item.Magical)
                {
                    html.Append("</i>");
                }

                addComma = true;
            }

            if (html.Length > 0)
            {
                html.Append("<br />");
            }

            return html.ToString();
        }

        private string GetLanguagesHtml(Character character)
        {
            if (character.Languages.Count == 0)
                return "";

            StringBuilder html = new StringBuilder();
            bool addComma = false;

            html.Append("<b>Languages </b>");

            foreach (var item in character.Languages)
            {
                if (addComma)
                {
                    html.Append(", ");
                }

                if (item.Magical)
                {
                    html.Append("<i>");
                }

                html.Append(HttpUtility.HtmlEncode(item.Name));

                if (item.Magical)
                {
                    html.Append("</i>");
                }

                addComma = true;
            }

            if (html.Length > 0)
            {
                html.Append("<br />");
            }

            return html.ToString();
        }

        private string GetACModsHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;

            if (character.ACModifiers.Count > 0)
            {
                html.Append("; ");

                foreach (var item in character.ACModifiers)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    html.Append(HttpUtility.HtmlEncode(item));
                    addComma = true;
                }
            }

            return html.ToString();
        }

        private string GetDamageQualityHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;

            if (character.DamageQualities.Count > 0)
            {
                html.Append("; ");

                foreach (var item in character.DamageQualities)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    html.Append(HttpUtility.HtmlEncode(item));
                    addComma = true;
                }
            }

            if (character.DamageResistance.Count > 0)
            {
                addComma = false;
                html.Append("; <b>DR </b>");

                foreach (var item in character.DamageResistance)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    html.Append($"{HttpUtility.HtmlEncode(item.Amount)}/{HttpUtility.HtmlEncode(item.DamageType)}");
                }
            }

            html.Append("<br />");

            return html.ToString();
        }

        private string GetImmuneHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;
            var immunities = character.Immunities.Where(i => i.ImmunityType == "Immunity");

            if (immunities.Count() > 0)
            {
                html.Append("<b>Immunities </b>");

                foreach (var item in immunities)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    html.Append(HttpUtility.HtmlEncode(item.Quality));
                    addComma = true;
                }

                html.Append("<br />");
            }

            return html.ToString();
        }

        private string GetResistHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;
            var immunities = character.Immunities.Where(i => i.ImmunityType == "Resistance");

            if (immunities.Count() > 0)
            {
                html.Append("<b>Resist </b>");

                foreach (var item in immunities)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    html.Append(HttpUtility.HtmlEncode(item.Quality));
                    addComma = true;
                }

                html.Append("<br />");
            }

            return html.ToString();
        }

        private string GetWeaknessHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;

            if (character.Weaknesses.Count > 0)
            {
                html.Append("<b>Weakness </b>");

                foreach (var item in character.Weaknesses)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    html.Append(HttpUtility.HtmlEncode(item));
                    addComma = true;
                }

                html.Append("<br />");
            }

            return html.ToString();
        }

        private string GetAttacksHtml(Character character)
        {
            StringBuilder html = new StringBuilder();

            if (character.Attacks.Count > 0)
            {
                bool firstAttack = true;
                bool hasAttacks = false;
                Attack prevAttack = null;

                foreach (var routine in character.Attacks)
                {
                    if (hasAttacks)
                    {
                        html.Append(" or <br />");
                        hasAttacks = false;
                    }

                    foreach (Attack item in routine.Attacks)
                    {
                        if (hasAttacks)
                        {
                            html.Append(" and<br />");
                        }

                        if (prevAttack == null || item.AttackType != prevAttack.AttackType)
                        {
                            html.Append($"<b>{item.AttackType} </b>");
                            firstAttack = true;
                        }

                        if (item.Crit == "x2" || item.Crit == "")
                        {
                            if (firstAttack)
                            {
                                html.Append(HttpUtility.HtmlEncode($"{item.Weapon} ({item.Damage})"));
                            }
                            else
                            {
                                html.Append($"<span class=\"indent\">{HttpUtility.HtmlEncode(item.Weapon)} ({HttpUtility.HtmlEncode(item.Damage)})</span>");
                            }
                        }
                        else
                        {
                            if (firstAttack)
                            {
                                html.Append($"{HttpUtility.HtmlEncode(item.Weapon)} ({HttpUtility.HtmlEncode(item.Damage)} {item.Crit})");
                            }
                            else
                            {
                                html.Append($"<span class=\"indent\">{HttpUtility.HtmlEncode(item.Weapon)} ({HttpUtility.HtmlEncode(item.Damage)} {HttpUtility.HtmlEncode(item.Crit)})</span>");
                            }
                        }

                        firstAttack = false;
                        prevAttack = item;
                        hasAttacks = true;
                    }

                    if (routine.Option != "")
                    {
                        html.Append(' ');
                        html.Append(HttpUtility.HtmlEncode(routine.Option));
                    }
                }
            }

            if (html.Length > 0)
                html.Append("<br />");

            return html.ToString();
        }

        private string GetAttackOptionsHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;

            if (character.AttackOptions.Count > 0)
            {
                html.Append("<b>Atk Options </b>");

                foreach (var item in character.AttackOptions)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    html.Append(HttpUtility.HtmlEncode(item));
                    addComma = true;
                }

                html.Append("<br />");
            }

            return html.ToString();
        }

        private string GetSpecialActionsHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;

            if (character.SpecialActions.Count > 0)
            {
                html.Append("<b>Special Actions </b>");

                foreach (var item in character.SpecialActions)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    html.Append(HttpUtility.HtmlEncode(item));
                    addComma = true;
                }

                html.Append("<br />");
            }

            return html.ToString();
        }

        private string GetCombatGearHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;
            var possessions = character.Possessions.Where(g => g.CombatGear == true);

            if (possessions.Count() > 0)
            {
                html.Append("<b>Combat Gear </b>");

                foreach (var item in possessions)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    if (item.MagicItem)
                    {
                        html.Append($"<i>{HttpUtility.HtmlEncode(item.Name)}</i>");
                    }
                    else
                    {
                        html.Append(HttpUtility.HtmlEncode(item.Name));
                    }

                    addComma = true;
                }

                html.Append("<br />");
            }

            return html.ToString();
        }

        private string GetSpellcastingHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;
            bool addClassName = false;

            if (character.SpellCastingClasses.Count > 0)
            {
                if (character.SpellCastingClasses.Count > 1)
                    addClassName = true;

                foreach (var casterClass in character.SpellCastingClasses)
                {
                    html.Append("<b>");

                    if (addClassName)
                    {
                        html.Append($"{HttpUtility.HtmlEncode(casterClass.Name)} ");
                    }

                    if (casterClass.PreparesSpells)
                    {
                        html.Append("Spells Prepared ");
                    }
                    else
                    {
                        html.Append("Spells Known ");
                    }

                    html.Append("</b>");
                    html.Append($"(CL {casterClass.CasterLevel}{GetOrdinal(casterClass.CasterLevel)}");

                    if (casterClass.SpellPen > 0)
                    {
                        html.Append($", spell pen {casterClass.SpellPen}");
                    }

                    if (casterClass.SpellFail > 0)
                    {
                        html.Append($", {casterClass.SpellFail}% arcane spell failure chance");
                    }

                    html.Append("):<br />");

                    for (int i = 9; i >= 0; i--)
                    {
                        addComma = false;

                        if (casterClass.SpellLevels[i].SpellSlots.Count > 0)
                        {
                            html.Append("<span class=\"indent\">");

                            if (i == 0)
                            {
                                html.Append("0");
                            }
                            else
                            {
                                html.Append($"{i}{GetOrdinal(i)}");
                            }

                            if (!casterClass.PreparesSpells)
                            {
                                html.Append($" ({casterClass.SpellLevels[i].SpellsPerDay}/day)");
                            }

                            html.Append(HtmlEntities.EmDash);

                            foreach (var spell in casterClass.SpellLevels[i].SpellSlots)
                            {
                                StringBuilder description = new StringBuilder();

                                if (addComma)
                                {
                                    html.Append(", ");
                                }

                                html.Append($"<i>{HttpUtility.HtmlEncode(spell.SpellName)}</i>");

                                if (spell.DomainSpell && casterClass.HasDomians)
                                {
                                    html.Append("<sup>D</sup>");
                                }

                                //html.Append("</i>");

                                if (spell.Attack != "")
                                {
                                    if (description.Length > 0)
                                    {
                                        description.Append("; ");
                                    }

                                    description.Append(HttpUtility.HtmlEncode(spell.Attack));
                                }

                                if (spell.DC != "")
                                {
                                    if (description.Length > 0)
                                    {
                                        description.Append("; ");
                                    }

                                    description.Append($"DC {HttpUtility.HtmlEncode(spell.DC)}");
                                }

                                if (spell.CasterLevel != "")
                                {
                                    if (description.Length > 0)
                                    {
                                        description.Append("; ");
                                    }

                                    description.Append($"CL {HttpUtility.HtmlEncode(spell.CasterLevel)}{GetOrdinal(int.Parse(spell.CasterLevel))}");
                                }

                                if (description.Length > 0)
                                    html.Append($" ({description.ToString()})");

                                addComma = true;
                            }

                            html.Append("</span><br />");
                        }
                    }

                    if (casterClass.HasDomians)
                    {
                        html.Append("D: Domain spell. Deity: ");
                        html.Append(casterClass.Deity);
                        html.Append(".<br />");
                        html.Append($"Domains: ");

                        addComma = false;

                        for (int i = 0; i < 2; i++)
                        {
                            if (casterClass.Domains[i].Name != "")
                            {
                                if (addComma)
                                {
                                    html.Append(", ");

                                }

                                html.Append(casterClass.Domains[i].Name);

                                if (casterClass.Domains[i].Description != "")
                                {
                                    html.Append($" ({casterClass.Domains[i].Description})");
                                }

                                addComma = true;
                            }
                        }
                    }
                }

                html.Append("<br />");
            }

            return html.ToString();
        }

        private string GetSpellLikeHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;

            if (character.SpellLikeAbilities.Count > 0)
            {
                int count = 0;

                foreach (var duration in character.SpellLikeAbilities)
                {
                    count += duration.Value.Count;
                }

                if (count > 0)
                {
                    html.Append($"<b>Spell-Like Abilities </b> (CL {character.SpellLikeCasterLevel}{GetOrdinal(character.SpellLikeCasterLevel)}):");

                    foreach (var item in character.SpellLikeAbilities)
                    {
                        if (item.Value.Count == 0)
                            continue;

                        html.Append($"<br /><span class=\"indent\">{HttpUtility.HtmlEncode(item.Key)}&mdash;");
                        addComma = false;

                        foreach (var ability in item.Value)
                        {
                            StringBuilder description = new StringBuilder();

                            if (ability.Description != "")
                                description.Append(HttpUtility.HtmlEncode(ability.Description));

                            if (ability.Attack != "")
                            {
                                if (description.Length > 0)
                                    description.Append("; ");

                                description.Append($"{HttpUtility.HtmlEncode(ability.Attack)}");
                            }

                            if (ability.DC != "")
                            {
                                if (description.Length > 0)
                                    description.Append("; ");

                                description.Append($"DC {HttpUtility.HtmlEncode(ability.DC)}");
                            }

                            if (ability.CasterLevel != "")
                            {
                                if (description.Length > 0)
                                    description.Append("; ");

                                description.Append($"CL {HttpUtility.HtmlEncode(ability.CasterLevel)}{GetOrdinal(double.Parse(ability.CasterLevel))}");
                            }

                            if (addComma)
                            {
                                html.Append(", ");
                            }

                            html.Append($"<i>{ability.Name}</i>");

                            if (description.Length > 0)
                                html.Append($" ({description})");

                            addComma = true;
                        }

                        html.Append("</span>");
                    }

                    html.Append("<br />");
                }
            }

            return html.ToString();
        }

        private string GetSpecialQualityHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;

            if (character.SpecialQualities.Count > 0)
            {
                html.Append("<b>SQ </b>");

                foreach (var item in character.SpecialQualities)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    html.Append(HttpUtility.HtmlEncode(item));
                    addComma = true;
                }

                html.Append("<br />");
            }

            return html.ToString();
        }

        private string GetFeatsHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;

            if (character.Feats.Count > 0)
            {
                foreach (var item in character.Feats)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    html.Append(HttpUtility.HtmlEncode(item.Name));

                    if (item.BonusFeat)
                    {
                        html.Append("<sup>B</sup>");
                    }

                    addComma = true;
                }
            }
            else
            {
                html.Append(HtmlEntities.EmDash);
            }

            return html.ToString();
        }

        private string GetSkillsHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;

            if (character.Skills.Count > 0)
            {
                foreach (var item in character.Skills)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    html.Append(HttpUtility.HtmlEncode($"{item.Name} {item.Modifer:+0;-0}"));
                    addComma = true;
                }
            }
            else
            {
                html.Append(HtmlEntities.EmDash);
            }

            return html.ToString();
        }

        private string GetPossessionsHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;
            var possessions = character.Possessions.Where(g => g.CombatGear == false);
            int count = character.Possessions.Where(g => g.CombatGear == true).Count();

            if (possessions.Count() > 0)
            {
                html.Append("<b>Possessions </b>");

                if (count > 0)
                {
                    html.Append("combat gear plus ");
                }

                foreach (var item in possessions)
                {
                    if (addComma)
                    {
                        html.Append(", ");
                    }

                    if (item.MagicItem)
                    {
                        html.Append($"<i>{HttpUtility.HtmlEncode(item.Name)}</i>");
                    }
                    else
                    {
                        html.Append(HttpUtility.HtmlEncode(item.Name));
                    }

                    addComma = true;
                }

                html.Append("<br />");
            }

            return html.ToString();
        }

        private string GetSpellBookHtml(Character character)
        {
            StringBuilder html = new StringBuilder();
            bool addComma = false;
            bool hasLevel = false;

            int count = 0;

            foreach (var level in character.Spellbook)
            {
                count += level.Value.Count;
            }

            if (count > 0)
            {
                html.Append("<b>Spellbook</b> spells prepared plus ");

                foreach (var level in character.Spellbook)
                {
                    if (level.Value.Count > 0)
                    {
                        if (level.Key == 0)
                        {
                            html.Append("0");
                        }
                        else
                        {
                            if (hasLevel)
                                html.Append("; ");

                            html.Append($"{level.Key}{GetOrdinal(level.Key)}");
                        }

                        html.Append(HtmlEntities.EmDash);
                        addComma = false;

                        foreach (var spell in level.Value)
                        {
                            if (addComma)
                            {
                                html.Append(", ");
                            }

                            html.Append($"<i>{HttpUtility.HtmlEncode(spell)}</i>");
                            addComma = true;
                        }

                        hasLevel = true;
                    }
                }
            }

            return html.ToString();
        }

        private void PopulateFrequencyList()
        {
            comboBoxFrequency.Items.Clear();

            foreach (var item in activeCharacter.SpellLikeAbilities)
            {
                comboBoxFrequency.Items.Add(item.Key);
            }

            comboBoxFrequency.SelectedIndex = 0;

            if (comboBoxFrequency.Items.Count > 0)
            {
                linkLabelEditFrequency.Visible = true;
                linkLabelRemoveFrequency.Visible = true;
            }
            else
            {
                linkLabelEditFrequency.Visible = false;
                linkLabelRemoveFrequency.Visible = false;
            }
        }

        private string GetOrdinal(double number)
        {
            if (number < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(number), "Number must be non-negative.");
            }

            if (number < 10)
            {
                switch (number)
                {
                    case 1:
                        return "st";

                    case 2:
                        return "nd";

                    case 3:
                        return "rd";

                    default:
                        return "th";
                }
            }
            else
            {
                string num = number.ToString();

                switch (num.Substring(num.Length - 2))
                {
                    case "11":
                    case "12":
                    case "13":
                        return "th";

                    default:
                        return GetOrdinal(number % 10);
                }
            }
        }

        private void ImportSpellbook(string text)
        {
            string[] spells = text.Split(",", StringSplitOptions.TrimEntries);
            int level = comboBoxSpellbookLevel.SelectedIndex;

            activeCharacter.Spellbook[level].Clear();
            activeCharacter.Spellbook[level].AddRange(spells);

            loading = true;

            PopulateSpellbook();
            isDirty = true;

            loading = false;
        }

        private void ImportSpells(string text)
        {
            string[] spells = text.Split(",", StringSplitOptions.TrimEntries);
            List<SpellSlot> slots = new List<SpellSlot>();

            foreach (string spell in spells)
            {
                SpellSlot slot = new SpellSlot();
                slot.SpellName = spell;

                slots.Add(slot);
            }

            if (slots.Count > 0)
            {
                var castingClass = activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex];
                int level = comboBoxSpellLevel.SelectedIndex;

                castingClass.SpellLevels[level].SpellSlots.Clear();
                castingClass.SpellLevels[level].SpellSlots.AddRange(slots);

                loading = true;

                PopulateSpells(castingClass, level);
                isDirty = true;

                loading = false;
            }
        }

        private void ImportPossessions(string text)
        {
            List<Possession> itemList = new List<Possession>();

            string[] items = text.Split(',', StringSplitOptions.TrimEntries);

            foreach (string item in items)
            {
                Possession possession = new Possession();
                possession.Name = item;
                possession.CombatGear = false;
                possession.MagicItem = false;

                itemList.Add(possession);
            }

            if (itemList.Count > 0)
            {
                activeCharacter.Possessions.Clear();
                activeCharacter.Possessions.AddRange(itemList);

                loading = true;

                PopulatePossessions();
                isDirty = true;

                loading = false;
            }
        }

        private void ImportFeats(string text)
        {
            string[] feats = text.Split(",", StringSplitOptions.TrimEntries);

            activeCharacter.Feats.Clear();

            foreach (string feat in feats)
            {
                Feat item = new Feat();

                if (feat.ToUpper().EndsWith("B") || feat.EndsWith("*"))
                {
                    item.Name = feat.Substring(0, feat.Length - 1);
                    item.BonusFeat = true;
                }
                else
                {
                    item.Name = feat;
                    item.BonusFeat = false;
                }

                activeCharacter.Feats.Add(item);
            }

            loading = true;

            PopulateFeats();
            isDirty = true;

            loading = false;
        }
        private void ImportSkills(string text)
        {
            string[] skills = text.Split(",", StringSplitOptions.TrimEntries);
            List<Skill> skillList = new List<Skill>();

            foreach (string skill in skills)
            {
                int modPos = skill.IndexOf("+");

                if (modPos == -1)
                    modPos = skill.IndexOf("-");

                // if the modifier cannot be determined, ignore it
                if (modPos == -1)
                    continue;

                int mod;

                if (int.TryParse(skill.Substring(modPos), out mod))
                {
                    Skill item = new Skill();
                    item.Name = skill.Substring(0, modPos - 1);
                    item.Modifer = mod;

                    skillList.Add(item);
                }
            }

            if (skillList.Count > 0)
            {
                activeCharacter.Skills.Clear();
                activeCharacter.Skills.AddRange(skillList);

                loading = true;

                PopulateSkills();
                isDirty = true;

                loading = false;
            }
        }

        private void CopyCharacter()
        {
            if (activeCharacter == null)
                return;

            Cursor = Cursors.WaitCursor;

            try
            {
                copiedCharacter = new Character(activeCharacter);
            }
            catch (Exception ex)
            {
                TaskDialogPage page = new TaskDialogPage()
                {
                    Caption = "Copy Character",
                    Buttons = [TaskDialogButton.Close],
                    Heading = "Unable to copy character to the clipboard.",
                    Text = ex.Message,
                    Icon = TaskDialogIcon.Error,
                };

                TaskDialog.ShowDialog(page);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void PasteCharacter()
        {
            if (copiedCharacter == null)
                return;

            Character character = new Character(copiedCharacter);

            string name = character.Name + " - Copy";
            int index = 1;

            while (characters.Where(c => c.Name == name).Any())
            {
                name = $"{character.Name} - Copy {index++}";
            }

            character.Name = name;
            characters.Add(character);

            ListViewItem item = new ListViewItem()
            {
                Text = character.Name,
                Selected = true,
                Tag = character
            };

            if (character.IsMonster)
            {
                item.Group = listViewCharacters.Groups[1];
                item.ImageKey = "Monster";
            }
            else
            {
                item.Group = listViewCharacters.Groups[0];
                item.ImageKey = "NPC";
            }

            listViewCharacters.Items.Add(item);
        }

        // ---------------- Event Handlers -------------------------------

        private void FormMain_Load(object sender, EventArgs e)
        {
            LoadConfiguration();

            comboBoxAlignment.Items.AddRange(alignments.ToArray());
            comboBoxSize.Items.AddRange(sizes.ToArray());
            comboBoxType.Items.AddRange(creatureTypes.ToArray());
            comboBoxSubtype.Items.AddRange(creatureSubtypes.ToArray());

            toolTip.SetToolTip(pictureBoxInfoSenses, toolTips["senses"]);
            toolTip.SetToolTip(pictureBoxInfoAura, toolTips["aura"]);
            toolTip.SetToolTip(pictureBoxInfoLanguage, toolTips["language"]);
            toolTip.SetToolTip(pictureBoxInfoAC, toolTips["ac"]);
            toolTip.SetToolTip(pictureBoxInfoDR, toolTips["dr"]);
            toolTip.SetToolTip(pictureBoxInfoDamage, toolTips["damage"]);
            toolTip.SetToolTip(pictureBoxInfoImmune, toolTips["immunity"]);
            toolTip.SetToolTip(pictureBoxInfoWeakness, toolTips["weakness"]);
            toolTip.SetToolTip(pictureBoxInfoAtkOptions, toolTips["atkOptions"]);
            toolTip.SetToolTip(pictureBoxInfoSpecialActions, toolTips["specialActions"]);
            toolTip.SetToolTip(pictureBoxInfoSpecialQualities, toolTips["specialQuality"]);


            DoNewFile();
            isDirty = false;
        }

        private void comboBoxSpellLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            SpellcastingClass activeClass = activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex];

            loading = true;

            PopulateSpells(activeClass, comboBoxSpellLevel.SelectedIndex);
            upDownSpellsPerDay.Value = activeClass.SpellLevels[comboBoxSpellLevel.SelectedIndex].SpellsPerDay;

            loading = false;
        }

        private void comboBoxCastingClass_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            PopulateSpellCastingClass(activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex]);
        }

        private void comboBoxSpellbookLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            loading = true;

            PopulateSpellbook();

            loading = false;
        }

        private void textBoxCR_TextChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.CR = textBoxCR.Text;
                isDirty = true;
            }
        }

        private void checkBoxMonster_CheckedChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.IsMonster = checkBoxMonster.Checked;

                if (activeCharacter.IsMonster)
                {
                    listViewCharacters.SelectedItems[0].Group = listViewCharacters.Groups[1];
                    listViewCharacters.SelectedItems[0].ImageKey = "Monster";
                }
                else
                {
                    listViewCharacters.SelectedItems[0].Group = listViewCharacters.Groups[0];
                    listViewCharacters.SelectedItems[0].ImageKey = "NPC";
                }
                isDirty = true;
            }
        }

        private void textBoxRace_TextChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.Race = textBoxRace.Text;
                isDirty = true;
            }

        }

        private void textBoxClass_TextChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.ClassLevel = textBoxClass.Text;
                isDirty = true;
            }
        }

        private void comboBoxAlignment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.Alignment = comboBoxAlignment.Text;
                isDirty = true;
            }
        }

        private void comboBoxSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.Size = (CreatureSize)comboBoxSize.SelectedIndex;
                isDirty = true;

                switch ((CreatureSize)comboBoxSize.SelectedIndex)
                {
                    case CreatureSize.Fine:
                        comboBoxSpace.SelectedIndex = 0;
                        comboBoxReach.SelectedIndex = 0;
                        break;

                    case CreatureSize.Diminutive:
                        comboBoxSpace.SelectedIndex = 1;
                        comboBoxReach.SelectedIndex = 0;
                        break;

                    case CreatureSize.Tiny:
                        comboBoxSpace.SelectedIndex = 2;
                        comboBoxReach.SelectedIndex = 0;
                        break;

                    case CreatureSize.Small:
                        comboBoxSpace.SelectedIndex = 3;
                        comboBoxReach.SelectedIndex = 1;
                        break;

                    case CreatureSize.Medium:
                        comboBoxSpace.SelectedIndex = 3;
                        comboBoxReach.SelectedIndex = 1;
                        break;

                    case CreatureSize.Large:
                        comboBoxSpace.SelectedIndex = 4;
                        comboBoxReach.SelectedIndex = 2;
                        break;

                    case CreatureSize.Huge:
                        comboBoxSpace.SelectedIndex = 5;
                        comboBoxReach.SelectedIndex = 3;
                        break;

                    case CreatureSize.Gargantuan:
                        comboBoxSpace.SelectedIndex = 6;
                        comboBoxReach.SelectedIndex = 4;
                        break;

                    case CreatureSize.Colossal:
                        comboBoxSpace.SelectedIndex = 7;
                        comboBoxReach.SelectedIndex = 5;
                        break;
                }
            }
        }

        private void comboBoxType_TextChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.CreatureType = comboBoxType.Text;
                isDirty = true;
            }
        }

        private void comboBoxSubtype_TextChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.CreatureSubtype = comboBoxSubtype.Text;
                isDirty = true;
            }
        }

        private void upDownInit_ValueChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.Init = (int)upDownInit.Value;
                isDirty = true;
            }
        }

        private void upDownListen_ValueChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.Listen = (int)upDownListen.Value;
                isDirty = true;
            }
        }

        private void upDownSpot_ValueChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.Spot = (int)upDownSpot.Value;
                isDirty = true;
            }
        }

        private void dataGridViewSenses_RowValidating(object sender, DataGridViewCellCancelEventArgs e)
        {
            DataGridViewRow row = dataGridViewSenses.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.Senses.Count - 1 || loading)
                return;

            Quality quality = activeCharacter.Senses[e.RowIndex];
            quality.Name = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            quality.Magical = row.Cells[1].Value != null ? (bool)row.Cells[1].Value : false;

            isDirty = true;
        }

        private void dataGridViewSenses_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            if (activeCharacter == null)
                return;

            activeCharacter.Senses.Add(new Quality());
            isDirty = true;
        }

        private void toolStripButtonNew_Click(object sender, EventArgs e)
        {
            DoNewFile();
        }

        private void toolStripButtonOpen_Click(object sender, EventArgs e)
        {
            DoOpenFile();
        }

        private void toolStripSplitButtonSave_ButtonClick(object sender, EventArgs e)
        {
            ValidateChildren();
            SaveFile();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ValidateChildren();
            SaveFile();

        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ValidateChildren();
            SaveFileAs();
        }

        private void toolStripButtonAddCharacter_Click(object sender, EventArgs e)
        {
            AddCharacter();
        }

        private void toolStripButtonRemoveCharacter_Click(object sender, EventArgs e)
        {
            RemoveCharacter();
        }

        private void toolStripButtonGenerate_Click(object sender, EventArgs e)
        {
            GenerateStatBlock();
        }

        private void comboBoxSpace_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.Space = comboBoxSpace.Text;
            isDirty = true;
        }

        private void comboBoxReach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.Reach = comboBoxReach.Text;
            isDirty = true;
        }

        private void textBoxName_Validated(object sender, EventArgs e)
        {
            if (loading || activeCharacter == null)
                return;

            activeCharacter.Name = textBoxName.Text;
            listViewCharacters.SelectedItems[0].Text = textBoxName.Text;
            listViewCharacters.Sort();
        }

        private void dataGridViewAura_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewAura.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.Auras.Count - 1 || loading)
                return;

            activeCharacter.Auras[e.RowIndex].Name = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            activeCharacter.Auras[e.RowIndex].Description = row.Cells[1].Value != null ? row.Cells[1].Value.ToString() : "";
            activeCharacter.Auras[e.RowIndex].Magical = row.Cells[2].Value != null ? (bool)row.Cells[2].Value : false;

            isDirty = true;
        }

        private void dataGridViewAura_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.Auras.Add(new Aura());
            isDirty = true;
        }

        private void dataGridViewLanguages_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewLanguages.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.Languages.Count - 1 || loading)
                return;

            activeCharacter.Languages[e.RowIndex].Name = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            activeCharacter.Languages[e.RowIndex].Magical = row.Cells[1].Value != null ? (bool)row.Cells[1].Value : false;

            isDirty = true;
        }

        private void dataGridViewLanguages_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.Languages.Add(new Quality());
            isDirty = true;
        }

        private void dataGridViewLanguages_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            LoadCellAutoComplete(e.Control, languages.ToArray());
        }

        private void upDownAC_ValueChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.AC = (int)upDownAC.Value;
                isDirty = true;
            }
        }

        private void upDownTouchAC_ValueChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.TouchAC = (int)upDownTouchAC.Value;
                isDirty = true;
            }
        }

        private void upDownFlatFootAC_ValueChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.FlatFootAC = (int)upDownFlatFootAC.Value;
                isDirty = true;
            }
        }

        private void upDownHP_ValueChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.HP = (int)upDownHP.Value;
                isDirty = true;
            }
        }

        private void upDownHD_ValueChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.HD = (int)upDownHD.Value;
                isDirty = true;
            }
        }

        private void upDownSR_ValueChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.SR = (int)upDownSR.Value;
                isDirty = true;
            }
        }

        private void upDownFort_ValueChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.Fort = (int)upDownFort.Value;
                isDirty = true;
            }
        }

        private void upDownRef_ValueChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.Ref = (int)upDownRef.Value;
                isDirty = true;
            }
        }

        private void upDownWill_ValueChanged(object sender, EventArgs e)
        {
            if (!loading && activeCharacter != null)
            {
                activeCharacter.Will = (int)upDownWill.Value;
                isDirty = true;
            }
        }

        private void dataGridViewConditionalAC_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            LoadCellAutoComplete(e.Control, conditionalACItems.ToArray());
        }

        private void dataGridViewConditionalAC_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewConditionalAC.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.ACModifiers.Count - 1 || loading)
                return;

            activeCharacter.ACModifiers[row.Index] = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            isDirty = true;
        }

        private void dataGridViewConditionalAC_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.ACModifiers.Add("");
            isDirty = true;
        }

        private void dataGridViewDR_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewDR.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.DamageResistance.Count - 1 || loading)
                return;

            activeCharacter.DamageResistance[row.Index].DamageType = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            activeCharacter.DamageResistance[row.Index].Amount = row.Cells[1].Value != null ? int.Parse(row.Cells[1].Value.ToString()) : 0;

            isDirty = true;
        }

        private void dataGridViewDR_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.DamageResistance.Add(new DRItem());
            isDirty = true;
        }

        private void dataGridViewDamageQualities_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewDamageQualities.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.DamageQualities.Count - 1 || loading)
                return;

            activeCharacter.DamageQualities[row.Index] = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            isDirty = true;
        }

        private void dataGridViewDamageQualities_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.DamageQualities.Add("");
            isDirty = true;
        }

        private void dataGridViewImmune_RowValidating(object sender, DataGridViewCellCancelEventArgs e)
        {
            DataGridViewRow row = dataGridViewImmune.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.Immunities.Count - 1 || loading)
                return;

            activeCharacter.Immunities[e.RowIndex].ImmunityType = row.Cells[0] != null ? row.Cells[0].Value.ToString() : "";
            activeCharacter.Immunities[e.RowIndex].Quality = row.Cells[1] != null ? row.Cells[1].Value.ToString() : "";

            isDirty = true;
        }

        private void dataGridViewImmune_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.Immunities.Add(new Immunity());
            isDirty = true;
        }

        private void dataGridViewImmune_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {

            if (activeCharacter == null || e.Row.IsNewRow)
                return;

            activeCharacter.Immunities.RemoveAt(e.Row.Index);
            isDirty = true;
        }

        private void dataGridViewWeakness_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewWeakness.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.Weaknesses.Count - 1 || loading)
                return;

            activeCharacter.Weaknesses[row.Index] = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            isDirty = true;
        }

        private void dataGridViewWeakness_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.Weaknesses.Add("");
            isDirty = true;
        }


        private void dataGridViewWeakness_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.Weaknesses.RemoveAt(e.Row.Index);
            isDirty = true;
        }

        private void textBoxSpeed_TextChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.Speed = textBoxSpeed.Text;
            isDirty = true;
        }

        private void upDownBaseAttack_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.BaseAttack = (int)upDownBaseAttack.Value;
            isDirty = true;
        }

        private void upDownGrapple_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.Grapple = (int)upDownGrapple.Value;
            isDirty = true;
        }

        private void dataGridViewAttacks_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewAttacks.Rows[e.RowIndex];
            AttackRoutine routine = activeCharacter.Attacks[comboBoxAtkRoutine.SelectedIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > routine.Attacks.Count - 1 || loading)
                return;

            routine.Attacks[row.Index].AttackType = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            routine.Attacks[row.Index].Weapon = row.Cells[1].Value != null ? row.Cells[1].Value.ToString() : "";
            routine.Attacks[row.Index].Damage = row.Cells[2].Value != null ? row.Cells[2].Value.ToString() : "";
            routine.Attacks[row.Index].Crit = row.Cells[3].Value != null ? row.Cells[3].Value.ToString() : "";

            isDirty = true;
        }

        private void dataGridViewAttacks_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.Attacks[comboBoxAtkRoutine.SelectedIndex].Attacks.Add(new Attack());
            isDirty = true;
        }

        private void dataGridViewAttackOptions_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewAttackOptions.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.AttackOptions.Count - 1 || loading)
                return;

            activeCharacter.AttackOptions[row.Index] = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            isDirty = true;
        }

        private void dataGridViewAttackOptions_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.AttackOptions.Add("");
            isDirty = true;
        }

        private void dataGridViewAttackOptions_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.AttackOptions.RemoveAt(e.Row.Index);
            isDirty = true;
        }

        private void dataGridViewSpecialActions_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewSpecialActions.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.SpecialActions.Count - 1 || loading)
                return;

            activeCharacter.SpecialActions[row.Index] = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            isDirty = true;
        }

        private void dataGridViewSpecialActions_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.SpecialActions.Add("");
            isDirty = true;
        }

        private void dataGridViewSpecialActions_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
        }

        private void upDownSACasterLevel_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.SpellLikeCasterLevel = (int)upDownSACasterLevel.Value;
            isDirty = true;
        }

        private void dataGridViewSpellLike_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewSpellLike.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.SpellLikeAbilities[comboBoxFrequency.SelectedItem.ToString()].Count - 1 || loading)
                return;

            activeCharacter.SpellLikeAbilities[comboBoxFrequency.SelectedItem.ToString()][row.Index].Name = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            activeCharacter.SpellLikeAbilities[comboBoxFrequency.SelectedItem.ToString()][row.Index].Description = row.Cells[1].Value != null ? row.Cells[1].Value.ToString() : "";
            activeCharacter.SpellLikeAbilities[comboBoxFrequency.SelectedItem.ToString()][row.Index].Attack = row.Cells[2].Value != null ? row.Cells[2].Value.ToString() : "";
            activeCharacter.SpellLikeAbilities[comboBoxFrequency.SelectedItem.ToString()][row.Index].DC = row.Cells[3].Value != null ? row.Cells[3].Value.ToString() : "";
            activeCharacter.SpellLikeAbilities[comboBoxFrequency.SelectedItem.ToString()][row.Index].CasterLevel = row.Cells[4].Value != null ? row.Cells[4].Value.ToString() : "";
            isDirty = true;
        }

        private void dataGridViewSpellLike_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.SpellLikeAbilities[comboBoxFrequency.SelectedItem.ToString()].Add(new SpellLikeAbility());
            isDirty = true;
        }

        private void linkLabelAddSpellClass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (CastingClassDlog dlog = new CastingClassDlog())
            {
                if (dlog.ShowDialog() != DialogResult.OK)
                    return;

                dataGridViewSpells.Rows.Clear();

                SpellcastingClass spellcastingClass = new SpellcastingClass();
                spellcastingClass.Name = dlog.ClassName;

                activeCharacter.SpellCastingClasses.Add(spellcastingClass);

                comboBoxCastingClass.Items.Add(spellcastingClass.Name);
                comboBoxCastingClass.SelectedIndex = comboBoxCastingClass.Items.Count - 1;

                ShowCastingLinks(true);
            }
        }

        private void linkLabelEditSpellClass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (CastingClassDlog dlog = new CastingClassDlog())
            {
                if (dlog.ShowDialog() != DialogResult.OK)
                    return;

                comboBoxCastingClass.Items[comboBoxCastingClass.SelectedIndex] = dlog.ClassName;
                activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].Name = dlog.ClassName;

                isDirty = true;
            }
        }

        private void linkLabelRemoveSpellClass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (comboBoxCastingClass.SelectedIndex == -1)
            {
                TaskDialogMessageBox.Show(this, "Please select a spellcasting class.", "", "Remove Spellcasting Class");
                return;
            }

            if (TaskDialogMessageBox.Show(this, "Do you wish to remove the selected spellcasting class?", "", "Remove Spellcasting Class", StandardButtons.YesNo, TaskDialogIcon.Warning, MessageBoxDefaultButton.Button2) == TaskDialogButton.No)
                return;

            activeCharacter.SpellCastingClasses.RemoveAt(comboBoxCastingClass.SelectedIndex);
            comboBoxCastingClass.Items.RemoveAt(comboBoxCastingClass.SelectedIndex);

            isDirty = true;

            if (comboBoxCastingClass.Items.Count > 0)
            {
                comboBoxCastingClass.SelectedIndex = 0;
            }
            else
            {
                ShowCastingLinks(false);
            }
        }

        private void upDownCasterLevel_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].CasterLevel = (int)upDownCasterLevel.Value;
        }

        private void upDownSpellPen_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].SpellPen = (int)upDownSpellPen.Value;
        }

        private void upDownSpellFail_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].SpellFail = (int)upDownSpellFail.Value;

        }

        private void checkBoxPreparesSpells_CheckedChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].PreparesSpells = checkBoxPreparesSpells.Checked;
        }

        private void upDownSpellsPerDay_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].SpellLevels[comboBoxSpellLevel.SelectedIndex].SpellsPerDay = (int)upDownSpellsPerDay.Value;
        }

        private void dataGridViewSpells_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewSpells.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || comboBoxCastingClass.SelectedIndex == -1 || loading)
                return;

            SpellLevel spellLevel = activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].SpellLevels[comboBoxSpellLevel.SelectedIndex];

            if (row.Index > spellLevel.SpellSlots.Count - 1)
                return;

            spellLevel.SpellSlots[e.RowIndex].SpellName = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            spellLevel.SpellSlots[e.RowIndex].Attack = row.Cells[1].Value != null ? row.Cells[1].Value.ToString() : "";
            spellLevel.SpellSlots[e.RowIndex].DC = row.Cells[2].Value != null ? row.Cells[2].Value.ToString() : "";
            spellLevel.SpellSlots[e.RowIndex].CasterLevel = row.Cells[3].Value != null ? row.Cells[3].Value.ToString() : "";
            spellLevel.SpellSlots[e.RowIndex].DomainSpell = row.Cells[4].Value != null ? (bool)row.Cells[4].Value : false;
        }

        private void dataGridViewSpells_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].SpellLevels[comboBoxSpellLevel.SelectedIndex].SpellSlots.Add(new SpellSlot());
        }

        private void textBoxDeity_TextChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].Deity = textBoxDeity.Text;
        }

        private void dataGridViewDomains_RowValidating(object sender, DataGridViewCellCancelEventArgs e)
        {
            DataGridViewRow row = dataGridViewDomains.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || loading || activeCharacter.SpellCastingClasses.Count == 0 || row.Index > activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].Domains.Count())
                return;

            activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].Domains[row.Index].Name = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].Domains[row.Index].Description = row.Cells[1].Value != null ? row.Cells[1].Value.ToString() : "";
        }

        private void dataGridViewSpellbook_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewSpellbook.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.Spellbook[comboBoxSpellbookLevel.SelectedIndex].Count - 1 || loading)
                return;

            activeCharacter.Spellbook[comboBoxSpellbookLevel.SelectedIndex][row.Index] = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
        }

        private void dataGridViewSpellbook_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.Spellbook[comboBoxSpellbookLevel.SelectedIndex].Add("");
        }

        private void upDownStr_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.Str.Value = (int)upDownStr.Value;
        }

        private void upDownDex_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.Dex.Value = (int)upDownDex.Value;
        }

        private void upDownCon_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.Con.Value = (int)upDownCon.Value;
        }

        private void upDownInt_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.Int.Value = (int)upDownInt.Value;
        }

        private void upDownWis_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.Wis.Value = (int)upDownWis.Value;

        }

        private void upDownCha_ValueChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.Cha.Value = (int)upDownCha.Value;

        }

        private void dataGridViewSpecialQualities_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewSpecialQualities.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.SpecialQualities.Count - 1 || loading)
                return;

            activeCharacter.SpecialQualities[row.Index] = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
        }

        private void dataGridViewSpecialQualities_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.SpecialQualities.Add("");
        }

        private void dataGridViewSpecialQualities_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
        }

        private void dataGridViewFeats_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewFeats.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.Feats.Count - 1 || loading)
                return;

            activeCharacter.Feats[row.Index].Name = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            activeCharacter.Feats[row.Index].BonusFeat = row.Cells[1].Value != null ? (bool)row.Cells[1].Value : false; ;
        }

        private void dataGridViewFeats_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.Feats.Add(new Feat());
        }

        private void dataGridViewFeats_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
        }

        private void dataGridViewSkills_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewSkills.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.Skills.Count - 1 || loading)
                return;

            activeCharacter.Skills[row.Index].Name = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            activeCharacter.Skills[row.Index].Modifer = row.Cells[1].Value != null ? int.Parse(row.Cells[1].Value.ToString()) : 0;
        }

        private void dataGridViewSkills_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
        }

        private void dataGridViewSkills_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.Skills.Add(new Skill());
        }

        private void dataGridViewPossessions_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.Possessions.Add(new Possession());
        }

        private void dataGridViewPossessions_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewPossessions.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.Possessions.Count - 1 || loading)
                return;

            activeCharacter.Possessions[row.Index].Name = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            activeCharacter.Possessions[row.Index].CombatGear = row.Cells[1].Value != null ? (bool)(row.Cells[1].Value) : false;
            activeCharacter.Possessions[row.Index].MagicItem = row.Cells[2].Value != null ? (bool)(row.Cells[2].Value) : false;
        }

        private void dataGridViewPossessions_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
        }

        private void textBox_Enter(object sender, EventArgs e)
        {
            TextBox ctl = sender as TextBox;

            ctl.SelectAll();
        }

        private void upDown_Enter(object sender, EventArgs e)
        {
            NumericUpDown ctl = sender as NumericUpDown;

            ctl.Select(0, ctl.Text.Length);
        }

        private void comboBoxType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            activeCharacter.CreatureType = comboBoxType.Text;
            isDirty = true;
        }

        private void comboBoxFrequency_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dataGridViewSpellLike.IsCurrentCellInEditMode)
            {
                dataGridViewSpellLike.CancelEdit();
            }

            loading = true;
            PopulateSpellLikeAbilities();
            loading = false;
        }

        private void linkLabelAddFreqency_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            using (EditFrequencyDlog dlog = new EditFrequencyDlog(activeCharacter.SpellLikeAbilities.Select(k => k.Key).ToList()))
            {
                dlog.Text = "Add Frequency";

                if (dlog.ShowDialog() != DialogResult.OK)
                    return;

                activeCharacter.SpellLikeAbilities.Add(dlog.Frequency, new List<SpellLikeAbility>());
                comboBoxFrequency.Items.Add(dlog.Frequency);
                comboBoxFrequency.SelectedIndex = comboBoxFrequency.Items.Count - 1;

                linkLabelRemoveFrequency.Visible = true;
                linkLabelEditFrequency.Visible = true;
            }
        }

        private void linkLabelEditFrequency_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            if (comboBoxFrequency.SelectedIndex == 0)
            {
                TaskDialogMessageBox.Show(this, "'At will' item cannot be edited.", "", "Edit Frequency", StandardButtons.Close, TaskDialogIcon.Error);
                return;
            }

            using (EditFrequencyDlog dlog = new EditFrequencyDlog(activeCharacter.SpellLikeAbilities.Select(k => k.Key).ToList()))
            {
                dlog.Frequency = comboBoxFrequency.Text;

                if (dlog.ShowDialog() != DialogResult.OK)
                    return;

                activeCharacter.SpellLikeAbilities.Add(dlog.Frequency, activeCharacter.SpellLikeAbilities[comboBoxFrequency.Text]); ;
                activeCharacter.SpellLikeAbilities.Remove(comboBoxFrequency.Text);

                comboBoxFrequency.Items[comboBoxFrequency.SelectedIndex] = dlog.Frequency;
            }
        }

        private void linkLabelRemoveFrequency_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            if (comboBoxFrequency.SelectedIndex == 0)
            {
                TaskDialogMessageBox.Show(this, "'At will' item cannot be removed.", "", "Remove Frequency", StandardButtons.Close, TaskDialogIcon.Error);
                return;
            }

            comboBoxFrequency.Items.RemoveAt(comboBoxFrequency.SelectedIndex);

            if (comboBoxFrequency.Items.Count == 1)
            {
                linkLabelRemoveFrequency.Visible = false;
                linkLabelEditFrequency.Visible = false;
            }
        }

        private void checkBoxStr_CheckedChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            upDownStr.Enabled = checkBoxStr.Checked;
            activeCharacter.Str.Enabled = checkBoxStr.Checked;
        }

        private void checkBoxDex_CheckedChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            upDownDex.Enabled = checkBoxDex.Checked;
            activeCharacter.Dex.Enabled = checkBoxDex.Checked;
        }

        private void checkBoxCon_CheckedChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            upDownCon.Enabled = checkBoxCon.Checked;
            activeCharacter.Con.Enabled = checkBoxCon.Checked;
        }

        private void checkBoxInt_CheckedChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            upDownInt.Enabled = checkBoxInt.Checked;
            activeCharacter.Int.Enabled = checkBoxInt.Checked;
        }

        private void checkBoxWis_CheckedChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            upDownWis.Enabled = checkBoxWis.Checked;
            activeCharacter.Wis.Enabled = checkBoxWis.Checked;
        }

        private void checkBoxCha_CheckedChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || loading)
                return;

            upDownCha.Enabled = checkBoxCha.Checked;
            activeCharacter.Cha.Enabled = checkBoxCha.Checked;
        }

        private void checkBoxDomains_CheckedChanged(object sender, EventArgs e)
        {
            if (activeCharacter == null || comboBoxCastingClass.SelectedIndex == -1)
                return;

            activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].HasDomians = checkBoxDomains.Checked;
            panelDomains.Visible = checkBoxDomains.Checked;
        }

        private void dataGridViewSenses_UserDeletingRow_1(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.Senses.RemoveAt(e.Row.Index);
            isDirty = true;
        }

        private void dataGridViewLanguages_UserDeletingRow_1(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.Languages.RemoveAt(e.Row.Index);
            isDirty = true;
        }

        private void dataGridViewAura_UserDeletingRow_1(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.Auras.RemoveAt(e.Row.Index);
            isDirty = true;
        }

        private void dataGridViewSQDefs_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridViewSADefs.Rows[e.RowIndex];

            if (activeCharacter == null || row.IsNewRow || e.RowIndex > activeCharacter.AbilityDescriptions.Count - 1 || loading)
                return;

            activeCharacter.AbilityDescriptions[row.Index].Name = row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : "";
            activeCharacter.AbilityDescriptions[row.Index].Type = row.Cells[1].Value != null ? row.Cells[1].Value.ToString() : "";
            activeCharacter.AbilityDescriptions[row.Index].Description = row.Cells[2].Value != null ? row.Cells[2].Value.ToString() : "";

            isDirty = true;
        }

        private void dataGridViewSQDefs_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            activeCharacter.AbilityDescriptions.Add(new AbilityDefinition());
            isDirty = true;
        }

        private void dataGridViewSQDefs_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1 || e.Row.Index > activeCharacter.AbilityDescriptions.Count - 1)
                return;

            activeCharacter.AbilityDescriptions.RemoveAt(e.Row.Index);
            isDirty = true;
        }

        private void toolTip_Popup(object sender, PopupEventArgs e)
        {
            using (Graphics g = Graphics.FromHwnd(Handle))
            {
                SizeF size = g.MeasureString(toolTip.GetToolTip(e.AssociatedControl), Font, 300);
                e.ToolTipSize = new Size((int)size.Width, (int)size.Height);
            }
        }

        private void dataGridViewConditionalAC_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.ACModifiers.RemoveAt(e.Row.Index);
            isDirty = true;
        }

        private void dataGridViewDR_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow)
                return;

            activeCharacter.DamageResistance.RemoveAt(e.Row.Index);
            isDirty = true;
        }

        private void dataGridViewDamageQualities_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.DamageQualities.RemoveAt(e.Row.Index);
            isDirty = true;
        }

        private void dataGridViewAttacks_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.Attacks.RemoveAt(e.Row.Index);
            isDirty = true;
        }

        private void dataGridViewAttackOptions_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            DataGridViewRow row = dataGridViewAttackOptions.Rows[e.Row.Index];

            if (activeCharacter == null || row.IsNewRow || row.Index > activeCharacter.AttackOptions.Count - 1 || loading)
                return;

            activeCharacter.AttackOptions.RemoveAt(row.Index);
            isDirty = true;
        }

        private void dataGridViewSpecialActions_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.SpecialActions.RemoveAt(e.Row.Index);
            isDirty = true;

        }

        private void dataGridViewSpellLike_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.SpellLikeAbilities[comboBoxFrequency.SelectedItem.ToString()].RemoveAt(e.Row.Index);
            isDirty = true;

        }

        private void dataGridViewSpells_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.SpellCastingClasses[comboBoxCastingClass.SelectedIndex].SpellLevels[comboBoxSpellLevel.SelectedIndex].SpellSlots.RemoveAt(e.Row.Index);

        }

        private void dataGridViewSpellbook_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.Spellbook[comboBoxSpellbookLevel.SelectedIndex].RemoveAt(e.Row.Index);

        }

        private void dataGridViewPossessions_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.Possessions.RemoveAt(e.Row.Index);
        }

        private void dataGridViewSpecialQualities_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter != null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.SpecialQualities.RemoveAt(e.Row.Index);

        }

        private void dataGridViewFeats_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter != null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.Feats.RemoveAt(e.Row.Index);

        }

        private void dataGridViewSkills_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (activeCharacter == null || e.Row.IsNewRow || e.Row.Index == -1)
                return;

            activeCharacter.Skills.RemoveAt(e.Row.Index);

        }

        private void buttonEditSpeed_Click(object sender, EventArgs e)
        {
            using (SpeedDialog dlog = new SpeedDialog())
            {
                if (dlog.ShowDialog() == DialogResult.OK)
                {
                    textBoxSpeed.Text = dlog.SpeedText;
                }
            }
        }

        private void linkLabelImportSkills_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (ImportDlog dlog = new ImportDlog())
            {
                if (dlog.ShowDialog(this) == DialogResult.OK)
                {
                    ImportSkills(dlog.ImportedText);
                }
            }
        }

        private void linkLabelImportFeats_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (ImportDlog dlog = new ImportDlog())
            {
                if (dlog.ShowDialog() == DialogResult.OK)
                {
                    ImportFeats(dlog.ImportedText);
                }
            }
        }

        private void linkLabelImportPossessions_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (ImportDlog dlog = new ImportDlog())
            {
                if (dlog.ShowDialog() == DialogResult.OK)
                {
                    ImportPossessions(dlog.ImportedText);
                }
            }
        }

        private void linkLabelImportSpells_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (ImportDlog dlog = new ImportDlog())
            {
                if (dlog.ShowDialog() == DialogResult.OK)
                {
                    ImportSpells(dlog.ImportedText);
                }
            }
        }

        private void linkLabelImportSpellbook_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (ImportDlog dlog = new ImportDlog())
            {
                if (dlog.ShowDialog() == DialogResult.OK)
                {
                    ImportSpellbook(dlog.ImportedText);
                }
            }
        }

        private void FormMain_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                if (e.KeyCode == Keys.N)
                {
                    DoNewFile();
                }

                if (e.KeyCode == Keys.O)
                {
                    DoOpenFile();
                }
            }
        }

        private void comboBoxAtkRoutine_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loading)
            {
                loading = true;
                PopulateAttacks();
                loading = false;
            }
        }

        private void linkLabelAddAttack_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            activeCharacter.Attacks.Add(new AttackRoutine());

            comboBoxAtkRoutine.Items.Add((comboBoxAtkRoutine.Items.Count + 1).ToString());
            comboBoxAtkRoutine.SelectedIndex = comboBoxAtkRoutine.Items.Count - 1;
        }

        private void linkLabelRemoveAttack_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (comboBoxAtkRoutine.Items.Count == 1)
            {
                TaskDialogMessageBox.Show(this, "Cannot remove the only attack routine.", "", "Remove Attack Routine", StandardButtons.Close, TaskDialogIcon.Error);
                return;
            }

            int index = comboBoxAtkRoutine.SelectedIndex;

            activeCharacter.Attacks.RemoveAt(index);
            comboBoxAtkRoutine.Items.RemoveAt(comboBoxAtkRoutine.Items.Count - 1);

            if (comboBoxAtkRoutine.SelectedIndex == -1)
                comboBoxAtkRoutine.SelectedIndex = comboBoxAtkRoutine.Items.Count - 1;
        }

        private void textBoxRoutineOption_TextChanged(object sender, EventArgs e)
        {
            if (loading)
                return;

            activeCharacter.Attacks[comboBoxAtkRoutine.SelectedIndex].Option = textBoxRoutineOption.Text;
        }

        private void listViewCharacters_DoubleClick(object sender, EventArgs e)
        {
            if (listViewCharacters.SelectedItems.Count == 0)
                return;

            GenerateStatBlock();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyCharacter();
        }

        private void contextMenuList_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (activeCharacter == null)
            {
                copyToolStripMenuItem.Visible = false;
                toolStripMenuSeperator1.Visible = false;
                toolStripMenuSeparator2.Visible = false;
                removeToolStripMenuItem.Visible = false;
                viewToolStripMenuItem.Visible = false;
            }
            else
            {
                copyToolStripMenuItem.Visible = true;
                toolStripMenuSeperator1.Visible = true;
                toolStripMenuSeparator2.Visible = true;
                removeToolStripMenuItem.Visible = true;
                viewToolStripMenuItem.Visible = true;
            }

            if (copiedCharacter != null)
            {
                pasteToolStripMenuItem.Enabled = true;
            }
            else
            {
                pasteToolStripMenuItem.Enabled = false;
            }
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PasteCharacter();
        }

        private void removeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RemoveCharacter();
        }

        private void viewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GenerateStatBlock();
        }

        private void addCharacterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddCharacter();
        }
    }
}
