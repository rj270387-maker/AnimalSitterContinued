using System;
using System.Collections.Generic;
using System.Linq;
using AnimalSitter.Framework;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Objects;
using AnimalSitter.Common;
using Object = StardewValley.Object;
using AnimalSitter.Integrations.GenericModConfigMenu;
using Microsoft.Xna.Framework.Input;
using StardewValley.Characters;

namespace AnimalSitter
{
    public class AnimalSitter : Mod
    {
        private SButton PetKey;
        private bool GrowUpEnabled = true;
        private bool MaxHappinessEnabled = true;
        private bool MaxFullnessEnabled = true;
        private bool HarvestEnabled = true;
        private bool PettingEnabled = true;
        private bool PettingPetEnabled = true;
        private bool MaxFriendshipEnabled = true;
        private bool MessagesEnabled = true;
        private string Checker = "spouse";
        private int CostPerAnimal;
        private bool TakeTrufflesFromPigs = true;
        private Vector2 ChestCoords = new Vector2(87f, 18f);
        private string ChestLocation = "Farm";
        private bool BypassInventory;
        private string ChestDefs = "";
        private bool isFirstTimeTruffle = true;
        private ModConfig Config;
        private ChestManager ChestManager;
        private readonly Random RandomDialogue = new Random();

        public override void Entry(IModHelper helper)
        {
            this.Config = this.Helper.ReadConfig<ModConfig>();
            this.ChestManager = new ChestManager(this.Monitor);
            I18n.Init(helper.Translation);

            helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
            helper.Events.Input.ButtonPressed += this.OnButtonPressed;
            helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
            helper.Events.GameLoop.DayStarted += this.OnDayStarted;
        }

        private void OnDayStarted(object sender, DayStartedEventArgs e)
        {
            this.isFirstTimeTruffle = true;
        }
        private void OnGameLaunched(object sender, GameLaunchedEventArgs e)
        {
            var configMenu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu is null)
                return;

            configMenu.Register(
                mod: this.ModManifest,
                reset: () => this.Config = new ModConfig(),
                save: () => this.Helper.WriteConfig(this.Config)
            );

            configMenu.AddKeybind(mod: this.ModManifest,
                name: () => I18n.Config_KeyBind(),
                tooltip: () => I18n.Config_KeyBind_Description(),
                getValue: () => SButtonExtensions.ToSButton((Keys)Enum.Parse(typeof(Keys), this.Config.KeyBind)),
                setValue: value => { this.Config.KeyBind = value.ToString(); this.ImportConfiguration(); });

            configMenu.AddBoolOption(mod: this.ModManifest,
                name: () => I18n.Config_GrowUpEnabled(),
                tooltip: () => I18n.Config_GrowUpEnabled_Description(),
                getValue: () => this.Config.GrowUpEnabled,
                setValue: value => { this.Config.GrowUpEnabled = value; this.ImportConfiguration(); });

            configMenu.AddBoolOption(mod: this.ModManifest,
                name: () => I18n.Config_MaxHappinessEnabled(),
                tooltip: () => I18n.Config_MaxHappinessEnabled_Description(),
                getValue: () => this.Config.MaxHappinessEnabled,
                setValue: value => { this.Config.MaxHappinessEnabled = value; this.ImportConfiguration(); });

            configMenu.AddBoolOption(mod: this.ModManifest,
                name: () => I18n.Config_MaxFullnessEnabled(),
                tooltip: () => I18n.Config_MaxFullnessEnabled_Description(),
                getValue: () => this.Config.MaxFullnessEnabled,
                setValue: value => { this.Config.MaxFullnessEnabled = value; this.ImportConfiguration(); });

            configMenu.AddBoolOption(mod: this.ModManifest,
                name: () => I18n.Config_HarvestEnabled(),
                tooltip: () => I18n.Config_HarvestEnabled_Description(),
                getValue: () => this.Config.HarvestEnabled,
                setValue: value => { this.Config.HarvestEnabled = value; this.ImportConfiguration(); });

            configMenu.AddBoolOption(mod: this.ModManifest,
                name: () => I18n.Config_PettingEnabled(),
                tooltip: () => I18n.Config_PettingEnabled_Description(),
                getValue: () => this.Config.PettingEnabled,
                setValue: value => { this.Config.PettingEnabled = value; this.ImportConfiguration(); });

            configMenu.AddBoolOption(mod: this.ModManifest,
                name: () => I18n.Config_PettingPetEnabled(),
                tooltip: () => I18n.Config_PettingPetEnabled_Description(),
                getValue: () => this.Config.PettingPetEnabled,
                setValue: value => { this.Config.PettingPetEnabled = value; this.ImportConfiguration(); });

            configMenu.AddBoolOption(mod: this.ModManifest,
                name: () => I18n.Config_MaxFriendshipEnabled(),
                tooltip: () => I18n.Config_MaxFriendshipEnabled_Description(),
                getValue: () => this.Config.MaxFriendshipEnabled,
                setValue: value => { this.Config.MaxFriendshipEnabled = value; this.ImportConfiguration(); });

            configMenu.AddNumberOption(mod: this.ModManifest,
                name: () => I18n.Config_CostPerAction(),
                tooltip: () => I18n.Config_CostPerAction_Description(),
                getValue: () => this.Config.CostPerAction,
                setValue: value => { this.Config.CostPerAction = value; this.ImportConfiguration(); });

            configMenu.AddTextOption(mod: this.ModManifest,
                name: () => I18n.Config_WhoChecks(),
                tooltip: () => I18n.Config_WhoChecks_Description(),
                getValue: () => this.Config.WhoChecks,
                setValue: value => { this.Config.WhoChecks = value; this.ImportConfiguration(); },
                allowedValues: new string[] { "spouse", "pet", "Shane", "Haley", "Alex", "Leah", "Marnie" });

            configMenu.AddBoolOption(mod: this.ModManifest,
                name: () => I18n.Config_EnableMessages(),
                tooltip: () => I18n.Config_EnableMessages_Description(),
                getValue: () => this.Config.EnableMessages,
                setValue: value => { this.Config.EnableMessages = value; this.ImportConfiguration(); });

            configMenu.AddBoolOption(mod: this.ModManifest,
                name: () => I18n.Config_TakeTrufflesFromPigs(),
                tooltip: () => I18n.Config_TakeTrufflesFromPigs_Description(),
                getValue: () => this.Config.TakeTrufflesFromPigs,
                setValue: value => { this.Config.TakeTrufflesFromPigs = value; this.ImportConfiguration(); });

            configMenu.AddBoolOption(mod: this.ModManifest,
                name: () => I18n.Config_BypassInventory(),
                tooltip: () => I18n.Config_BypassInventory_Description(),
                getValue: () => this.Config.BypassInventory,
                setValue: value => { this.Config.BypassInventory = value; this.ImportConfiguration(); });

            configMenu.AddTextOption(mod: this.ModManifest,
                name: () => I18n.Config_ChestCoords(),
                tooltip: () => I18n.Config_ChestCoords_Description(),
                getValue: () => $"{this.Config.ChestCoords.X},{this.Config.ChestCoords.Y}",
                setValue: value =>
                {
                    string[] xy = value.Split(',');
                    if (xy.Length != 2) xy = new string[] { "87", "18" };
                    this.Config.ChestCoords = new Vector2(float.Parse(xy[0]), float.Parse(xy[1]));
                    this.ImportConfiguration();
                });

            configMenu.AddTextOption(mod: this.ModManifest,
                name: () => "Chest Location",
                tooltip: () => "Location of the target chest (or hover over any chest and press the mod key to bind it).",
                getValue: () => this.Config.ChestLocation ?? "Farm",
                setValue: value => { this.Config.ChestLocation = string.IsNullOrWhiteSpace(value) ? "Farm" : value.Trim(); this.ImportConfiguration(); });

            configMenu.AddTextOption(mod: this.ModManifest,
                name: () => I18n.Config_ChestDefs(),
                tooltip: () => I18n.Config_ChestDefs_Description(),
                getValue: () => this.Config.ChestDefs,
                setValue: value => { this.Config.ChestDefs = value; this.ImportConfiguration(); });
        }

        private void OnSaveLoaded(object sender, SaveLoadedEventArgs e)
        {
            this.ImportConfiguration();
            this.Monitor.Log(I18n.Log_ChestCoords(x: this.ChestCoords.X, y: this.ChestCoords.Y), LogLevel.Trace);
        }

        private void ImportConfiguration()
        {
            if (!Enum.TryParse(this.Config.KeyBind, true, out this.PetKey))
            {
                this.PetKey = SButton.O;
                this.Monitor.Log(I18n.Log_ErrorParsingKeyBingding(default_value: this.PetKey));
            }

            this.PettingEnabled = this.Config.PettingEnabled;
            this.PettingPetEnabled = this.Config.PettingPetEnabled;
            this.GrowUpEnabled = this.Config.GrowUpEnabled;
            this.MaxHappinessEnabled = this.Config.MaxHappinessEnabled;
            this.MaxFriendshipEnabled = this.Config.MaxFriendshipEnabled;
            this.MaxFullnessEnabled = this.Config.MaxFullnessEnabled;
            this.HarvestEnabled = this.Config.HarvestEnabled;
            this.Checker = this.Config.WhoChecks;
            this.MessagesEnabled = this.Config.EnableMessages;
            this.TakeTrufflesFromPigs = this.Config.TakeTrufflesFromPigs;
            this.ChestCoords = this.Config.ChestCoords;
            this.ChestLocation = string.IsNullOrWhiteSpace(this.Config.ChestLocation) ? "Farm" : this.Config.ChestLocation;
            this.BypassInventory = this.Config.BypassInventory;
            this.ChestDefs = this.Config.ChestDefs;

            if (this.ChestManager != null)
            {
                this.ChestManager.ParseChests(this.ChestDefs);
                this.ChestManager.SetDefault(this.ChestCoords, this.ChestLocation);
            }

            this.CostPerAnimal = this.Config.CostPerAction < 0 ? 0 : this.Config.CostPerAction;
        }

        private void OnButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsPlayerFree || e.Button != this.PetKey)
                return;

            Vector2 cursorTile = e.Cursor.Tile;
            if (Game1.currentLocation != null && Game1.currentLocation.Objects.TryGetValue(cursorTile, out Object hoveredObj) && hoveredObj is Chest)
            {
                this.Config.ChestCoords = cursorTile;
                this.Config.ChestLocation = Game1.currentLocation.NameOrUniqueName;
                this.Helper.WriteConfig(this.Config);
                this.ImportConfiguration();

                Game1.addHUDMessage(new HUDMessage($"Animal Sitter: Target chest set to {this.ChestLocation} ({cursorTile.X}, {cursorTile.Y})", HUDMessage.newQuest_type));
                return;
            }

            try
            {
                this.IterateOverAnimals();
            }
            catch (Exception ex)
            {
                this.Monitor.Log(I18n.Log_ExceptionOnkeyreleased(ex: ex), LogLevel.Error);
            }
        }
        private void IterateOverAnimals()
        {
            Farmer farmer = Game1.player;
            Farm farm = Game1.getFarm();
            AnimalTasks stats = new AnimalTasks();

            if (farmer.hasPet() && this.PettingPetEnabled)
            {
                foreach (Pet pet in this.GetPets())
                {
                    try
                    {
                        pet.checkAction(farmer, pet.currentLocation ?? farm);
                        this.Monitor.Log(I18n.Log_PettingAnimal(animal_name: pet.Name), LogLevel.Trace);
                    }
                    catch (Exception ex) { this.Monitor.Log(I18n.Log_ExceptionOnkeyreleased(ex: ex), LogLevel.Error); }
                }
                this.WaterPetBowl();
            }

            foreach (FarmAnimal animal in this.GetAnimals())
            {
                Random random = Utility.CreateRandom(animal.myID.Value / 2.0, Game1.stats.DaysPlayed);
                try
                {
                    if (!animal.wasPet.Value && this.PettingEnabled)
                    {
                        animal.pet(Game1.player);
                        stats.AnimalsPet++;
                    }
                    if (this.GrowUpEnabled && animal.isBaby())
                    {
                        animal.age.Value = animal.age.Value + 1;
                        animal.reload(animal.home);
                        stats.Aged++;
                    }
                    if (this.MaxFullnessEnabled && animal.fullness.Value < byte.MaxValue)
                    {
                        animal.fullness.Value = byte.MaxValue;
                        stats.Fed++;
                    }
                    if (this.MaxHappinessEnabled && animal.happiness.Value < byte.MaxValue)
                    {
                        animal.happiness.Value = byte.MaxValue;
                        stats.MaxHappiness++;
                    }
                    if (this.MaxFriendshipEnabled && animal.friendshipTowardFarmer.Value < 1000)
                    {
                        animal.friendshipTowardFarmer.Value = 1000;
                        stats.MaxFriendship++;
                    }
                    if (animal.currentProduce.Value != null && this.HarvestEnabled)
                    {
                        int stack = random.NextDouble() + Game1.player.team.AverageDailyLuck() * animal.GetAnimalData().DeluxeProduceLuckMultiplier < 0.7 ? 1 : 2;
                        if (animal.type.Value == "Pig")
                        {
                            if (this.TakeTrufflesFromPigs && this.isFirstTimeTruffle)
                            {
                                Object toAdd = new Object(animal.currentProduce.Value, stack, false, -1, animal.produceQuality.Value);
                                this.AddItemToInventory(toAdd, farmer);
                                stats.TrufflesHarvested++;
                            }
                        }
                        else
                        {
                            stack = animal.hasEatenAnimalCracker.Value ? stack * 2 : stack;
                            Object toAdd = new Object(animal.currentProduce.Value, stack, false, -1, animal.produceQuality.Value);
                            this.AddItemToInventory(toAdd, farmer);
                            animal.currentProduce.Value = null;
                            stats.ProductsHarvested++;
                        }
                    }
                }
                catch (Exception ex) { this.Monitor.Log(I18n.Log_ExceptionOnkeyreleased(ex: ex), LogLevel.Error); }
            }

            this.isFirstTimeTruffle = false;
            this.HarvestTruffles(stats);
            this.HarvestCoops(stats);

            int actions = stats.GetTaskCount();
            bool gatheringOnly = stats.JustGathering();

            if (actions > 0 && this.CostPerAnimal > 0)
            {
                int totalCost = actions * this.CostPerAnimal;
                bool doesPlayerHaveEnoughCash = Game1.player.Money >= totalCost;
                Game1.player.Money = Math.Max(0, Game1.player.Money - totalCost);
                if (this.MessagesEnabled)
                    this.ShowMessage(actions, totalCost, doesPlayerHaveEnoughCash, gatheringOnly, stats);
            }
            else if (actions == 0 && this.CostPerAnimal > 0 && this.MessagesEnabled)
            {
                Game1.addHUDMessage(new HUDMessage(I18n.Log_NothingToDo()));
            }
        }

        private void HarvestTruffles(AnimalTasks stats)
        {
            Farmer farmer = Game1.player;
            Random random = new Random();

            Utility.ForEachLocation(location =>
            {
                List<Vector2> itemsToRemove = new List<Vector2>();
                foreach (KeyValuePair<Vector2, Object> keyvalue in location.Objects.Pairs)
                {
                    Object obj = keyvalue.Value;
                    if (obj.QualifiedItemId == "(O)430" || obj.Name == "Truffle")
                    {
                        bool doubleHarvest = false;
                        if (Game1.player.professions.Contains(16)) obj.Quality = 4;
                        double randomNum = random.NextDouble();
                        bool doubleChance = this.Checker.Equals("pet") ? (randomNum < 0.4) : (randomNum < 0.2);
                        if (Game1.player.professions.Contains(13) && doubleChance)
                        {
                            obj.Stack = 2;
                            doubleHarvest = true;
                        }
                        if (this.AddItemToInventory(obj, farmer))
                        {
                            itemsToRemove.Add(keyvalue.Key);
                            farmer.gainExperience(2, 7);
                            stats.TrufflesHarvested++;
                            if (doubleHarvest) { stats.TrufflesHarvested++; farmer.gainExperience(2, 7); }
                        }
                    }
                }
                foreach (Vector2 itemLocation in itemsToRemove) location.removeObject(itemLocation, false);
                return true;
            }, includeInteriors: false);
        }

        private void HarvestCoops(AnimalTasks stats)
        {
            Farmer farmer = Game1.player;
            Utility.ForEachLocation(location =>
            {
                if (location is not AnimalHouse) return true;
                List<Vector2> itemsToRemove = new List<Vector2>();
                foreach (KeyValuePair<Vector2, Object> keyvalue in location.Objects.Pairs)
                {
                    Object obj = keyvalue.Value;
                    if (obj.isAnimalProduct() || (obj.QualifiedItemId == "(O)107" && obj.Name != "Plush Bunny"))
                    {
                        if (this.AddItemToInventory(obj, farmer))
                        {
                            itemsToRemove.Add(keyvalue.Key);
                            stats.ProductsHarvested++;
                            farmer.gainExperience(0, 5);
                        }
                    }
                }
                foreach (Vector2 itemLocation in itemsToRemove) location.removeObject(itemLocation, false);
                return true;
            }, includeInteriors: true);
        }
        private bool AddItemToInventory(Object obj, Farmer farmer)
        {
            if (!this.BypassInventory && farmer.couldInventoryAcceptThisItem(obj))
            {
                farmer.addItemToInventory(obj);
                return true;
            }

            if (this.ChestManager.GetChest(obj.ParentSheetIndex) is Chest chest && chest.addItem(obj) == null)
                return true;

            if (this.ChestManager.GetDefaultChest() is Chest defaultChest && defaultChest.addItem(obj) == null)
                return true;

            if (farmer.couldInventoryAcceptThisItem(obj))
            {
                farmer.addItemToInventory(obj);
                return true;
            }

            return false;
        }

        private void ShowMessage(int numActions, int totalCost, bool doesPlayerHaveEnoughCash, bool gatheringOnly, AnimalTasks stats)
        {
            stats.NumActions = numActions;
            stats.TotalCost = totalCost;
            string message = "";

            if (this.Checker.ToLower() == "pet")
            {
                message += Game1.player.hasPet() ? (Game1.player.catPerson ? I18n.Log_Meow() : I18n.Log_Woof()) : I18n.Log_ImaginaryPetTakeCare();
                Game1.addHUDMessage(new HUDMessage(message));
            }
            else if (this.Checker.ToLower() == "spouse")
            {
                message += Game1.player.isMarriedOrRoommates() ? I18n.Dialog_Xdialog1(spouse: Game1.player.getSpouse().getName()) : I18n.Dialog_Xdialog2(num_actions: stats.NumActions);
                if (totalCost > 0 && this.CostPerAnimal > 0) message += I18n.Dialog_Xdialog3(total_cost: stats.TotalCost);
                Game1.addHUDMessage(new HUDMessage(message));
            }
            else if (gatheringOnly)
            {
                message += I18n.Dialog_Xdialog4(checker: this.Checker);
                if (totalCost > 0 && this.CostPerAnimal > 0) message += I18n.Dialog_Xdialog3(total_cost: stats.TotalCost);
                Game1.addHUDMessage(new HUDMessage(message));
            }
            else
            {
                NPC character = Game1.getCharacterFromName(this.Checker);
                if (character != null)
                {
                    message += this.GetRandomMessage("greeting", 1, 7);
                    message += character.Name switch
                    {
                        "Shane" => this.GetRandomMessage("Shane", 1, 2),
                        "Haley" => this.GetRandomMessage("Haley", 1, 2),
                        "Alex" => this.GetRandomMessage("Alex", 1, 2),
                        "Leah" => this.GetRandomMessage("Leah", 1, 2),
                        "Marnie" => this.GetRandomMessage("Marnie", 1, 2),
                        _ => I18n.Dialog_Xdialog5()
                    };
                    if (this.CostPerAnimal > 0)
                        message += doesPlayerHaveEnoughCash ? I18n.Dialog_Xdialog6(total_cost: stats.TotalCost) : this.GetRandomMessage("unfinishedmoney", 1, 8);
                    message += this.GetRandomMessage("smalltalk", 1, 14);
                    character.CurrentDialogue.Push(new Dialogue(character, "", message));
                    Game1.drawDialogue(character);
                }
                else
                {
                    Game1.addHUDMessage(new HUDMessage(I18n.Dialog_Xdialog7(checker: this.Checker, num_actions: stats.NumActions)));
                }
            }
        }

        private List<FarmAnimal> GetAnimals()
        {
            List<FarmAnimal> animals = new List<FarmAnimal>();
            Utility.ForEachLocation(location => { animals.AddRange(location.Animals.Values); return true; }, includeInteriors: true);
            return animals.Distinct().ToList();
        }

        private List<Pet> GetPets()
        {
            List<Pet> pets = new List<Pet>();
            Utility.ForEachLocation(location => { pets.AddRange(location.characters.OfType<Pet>()); return true; }, includeInteriors: true);
            return pets;
        }

        private void WaterPetBowl()
        {
            Utility.ForEachLocation(location =>
            {
                foreach (PetBowl item in location.buildings.OfType<PetBowl>())
                    item.watered.Set(true);
                return true;
            }, includeInteriors: false);
        }

        private string GetRandomMessage(string messageStoreName, int low = 1, int high = 4)
        {
            var rand = RandomDialogue.Next(low, high + 1);
            return messageStoreName switch
            {
                "greeting" => rand switch { 1 => I18n.Dialog_Greeting1(Game1.player.Name), 2 => I18n.Dialog_Greeting2(Game1.player.Name), 3 => I18n.Dialog_Greeting3(Game1.player.Name), 4 => I18n.Dialog_Greeting4(Game1.player.Name), 5 => I18n.Dialog_Greeting5(Game1.player.Name), 6 => I18n.Dialog_Greeting6(Game1.player.Name), 7 => I18n.Dialog_Greeting7(Game1.player.Name), _ => I18n.Dialog_Greeting1(Game1.player.Name) },
                "unfinishedmoney" => rand switch { 1 => I18n.Dialog_Unfinishedmoney1(), 2 => I18n.Dialog_Unfinishedmoney2(), 3 => I18n.Dialog_Unfinishedmoney3(), 4 => I18n.Dialog_Unfinishedmoney4(), 5 => I18n.Dialog_Unfinishedmoney5(), 6 => I18n.Dialog_Unfinishedmoney6(), 7 => I18n.Dialog_Unfinishedmoney7(), 8 => I18n.Dialog_Unfinishedmoney8(), _ => I18n.Dialog_Unfinishedmoney1() },
                "smalltalk" => rand switch { 1 => I18n.Dialog_Smalltalk1(), 2 => I18n.Dialog_Smalltalk2(), 3 => I18n.Dialog_Smalltalk3(), 4 => I18n.Dialog_Smalltalk4(), 5 => I18n.Dialog_Smalltalk5(), 6 => I18n.Dialog_Smalltalk6(), 7 => I18n.Dialog_Smalltalk7(), 8 => I18n.Dialog_Smalltalk8(), 9 => I18n.Dialog_Smalltalk9(), 10 => I18n.Dialog_Smalltalk10(), 11 => I18n.Dialog_Smalltalk11(), 12 => I18n.Dialog_Smalltalk12(), 13 => I18n.Dialog_Smalltalk13(), 14 => I18n.Dialog_Smalltalk14(), _ => I18n.Dialog_Smalltalk1() },
                "Shane" => rand == 2 ? I18n.Dialog_Shane2() : I18n.Dialog_Shane1(),
                "Haley" => rand == 2 ? I18n.Dialog_Haley2() : I18n.Dialog_Haley1(),
                "Alex" => I18n.Dialog_Alex1(),
                "Leah" => I18n.Dialog_Leah1(),
                "Marnie" => I18n.Dialog_Marnie1(),
                _ => "...$h#$e#"
            };
        }
    }
}
