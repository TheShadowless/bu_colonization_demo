using System;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Keeps Europe offer artwork and text aligned with each existing purchase callback.</summary>
public static class FrontierEuropeOfferSync
{
    [MenuItem("Tools/Frontier & Crown/Sync Europe Offer Labels")]
    public static void SyncOpenScene()
    {
        if (EditorApplication.isPlaying)
            throw new InvalidOperationException("Stop Play Mode before synchronizing saved offer labels.");

        var ui = UnityEngine.Object.FindFirstObjectByType<UIManager>();
        var game = UnityEngine.Object.FindFirstObjectByType<GameManager>();
        if (ui == null || game == null)
            throw new InvalidOperationException("Open Map01 before synchronizing Europe offers.");

        int updated = SyncPanel(ui.PurchaseShipPanel, ui, game, true)
                    + SyncPanel(ui.TrainUnitPanel, ui, game, false);
        if (updated > 0)
            EditorSceneManager.MarkSceneDirty(ui.gameObject.scene);
    }

    static int SyncPanel(GameObject panel, UIManager ui, GameManager game, bool ships)
    {
        if (panel == null)
            throw new InvalidOperationException("The Europe offer panel is not assigned.");

        string method = ships ? nameof(UIManager.AddNewShipInEurope)
                              : nameof(UIManager.CreateUnitDragInEuropePort);
        int updated = 0;
        foreach (var button in panel.GetComponentsInChildren<UnityEngine.UI.Button>(true))
        {
            for (int call = 0; call < button.onClick.GetPersistentEventCount(); call++)
            {
                if (button.onClick.GetPersistentTarget(call) != ui
                    || button.onClick.GetPersistentMethodName(call) != method)
                    continue;

                // Read the saved callback argument; hierarchy order is not a unit ID.
                var calls = new SerializedObject(button)
                    .FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
                var savedCall = calls.GetArrayElementAtIndex(call);
                int id = savedCall.FindPropertyRelative("m_Arguments.m_IntArgument").intValue;
                string label;
                int price;
                Sprite icon;
                if (ships)
                {
                    if (id < 0 || id >= game.NavalUnitData.Length)
                        throw new InvalidOperationException($"Invalid ship offer ID {id}.");
                    var data = game.NavalUnitData[id];
                    label = data.unitName; price = data.price; icon = data.shipIcon;
                }
                else
                {
                    if (id < 0 || id >= game.LandUnitData.Length)
                        throw new InvalidOperationException($"Invalid land offer ID {id}.");
                    var data = game.LandUnitData[id];
                    label = data.unitName; price = data.price; icon = data.unitIcon;
                }

                var nameText = button.transform.Find("ProfessionText (TMP)")?.GetComponent<TMP_Text>();
                var priceText = button.transform.Find("PriceText (TMP)")?.GetComponent<TMP_Text>();
                var image = button.transform.Find("UnitImage")?.GetComponent<UnityEngine.UI.Image>();
                if (nameText == null || priceText == null || image == null || icon == null)
                    throw new InvalidOperationException($"Incomplete offer visuals on {button.name}.");
                if (nameText.text == label && priceText.text == price + " GOLD" && image.sprite == icon)
                    continue;

                Undo.RecordObjects(new UnityEngine.Object[] {nameText, priceText, image}, "Sync Europe offer");
                nameText.text = label;
                priceText.text = price + " GOLD";
                image.sprite = icon;
                EditorUtility.SetDirty(nameText);
                EditorUtility.SetDirty(priceText);
                EditorUtility.SetDirty(image);
                updated++;
            }
        }
        return updated;
    }
}
