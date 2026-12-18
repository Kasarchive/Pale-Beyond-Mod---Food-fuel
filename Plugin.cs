using BepInEx;
using CoffeeBox;
using CoffeeBox.Ink;
using CoffeeBox.Utilities;
using UnityEngine;

namespace PaleBeyondResourceEditor
{
    [BepInPlugin("com.kasarchive.palebeyond.resourceeditor", "Pale Beyond Resource Editor", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private bool showMenu = false;
        private Rect windowRect = new Rect(20, 20, 260, 200);
        private string foodInput = "50";
        private string fuelInput = "50";

        private void Update()
        {
            // Press F8 to toggle the menu
            if (Input.GetKeyDown(KeyCode.F8))
            {
                showMenu = !showMenu;
                SyncInputs();
            }
        }

        private void SyncInputs()
        {
            if (MonoSingleton<ResourceManager>.Instance == null) return;
            foodInput = MonoSingleton<ResourceManager>.Instance.FoodValue.ToString();
            fuelInput = MonoSingleton<ResourceManager>.Instance.FuelValue.ToString();
        }

        private void OnGUI()
        {
            if (!showMenu) return;
            windowRect = GUI.Window(94821, windowRect, DrawWindow, "Food & Fuel Editor (F8)");
        }

        private void DrawWindow(int id)
        {
            if (!InkVariableManager.IsInitialised || MonoSingleton<ResourceManager>.Instance == null)
            {
                GUILayout.Label("Load into a save first.");
                GUI.DragWindow();
                return;
            }

            var rm = MonoSingleton<ResourceManager>.Instance;

            // --- FOOD ---
            GUILayout.Label($"Food: {rm.FoodValue} / {rm.FoodMax}");
            GUILayout.BeginHorizontal();
            foodInput = GUILayout.TextField(foodInput, GUILayout.Width(60));
            if (GUILayout.Button("Set"))
            {
                if (int.TryParse(foodInput, out int val))
                    SetResource("RESOURCE_FOOD", val);
            }
            if (GUILayout.Button("+10")) AddResource("Food", 10);
            if (GUILayout.Button("-10")) AddResource("Food", -10);
            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            // --- FUEL ---
            GUILayout.Label($"Fuel: {rm.FuelValue} / {rm.FuelMax}");
            GUILayout.BeginHorizontal();
            fuelInput = GUILayout.TextField(fuelInput, GUILayout.Width(60));
            if (GUILayout.Button("Set"))
            {
                if (int.TryParse(fuelInput, out int val))
                    SetResource("RESOURCE_FUEL", val);
            }
            if (GUILayout.Button("+10")) AddResource("Fuel", 10);
            if (GUILayout.Button("-10")) AddResource("Fuel", -10);
            GUILayout.EndHorizontal();

            GUI.DragWindow();
        }

        private void SetResource(string inkVarName, int amount)
        {
            InkVariableManager.Set(inkVarName, amount);
            MonoSingleton<ResourceManager>.Instance.REFRESH();
            SyncInputs();
        }

        private void AddResource(string resourceName, int delta)
        {
            ResourceManager.DEBUG_AlterResource(resourceName, delta.ToString());
            SyncInputs();
        }
    }
}
