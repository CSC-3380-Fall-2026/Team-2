using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

//
[DisallowMultipleComponent]
public class settingsMenu : MonoBehaviour {
    
    [Serializable]
    private class VolumeRow {
        public TMP_Text percentage;
        public Image[] blocks = new Image[audioHandler.maxStep];
    }

    [Header("Panels")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Vol Rows")]
    [SerializeField] private VolumeRow musicRow = new VolumeRow();
    [SerializeField] private VolumeRow sfxRow = new VolumeRow();

    [Header("Step Blocks")]
    [SerializeField] private Color filledColor = new Color32(111, 219, 173, 255);
    [SerializeField] private Color emptyColor = new Color32(53, 60, 73, 255);

    //Opens the settings Panel and refreshes both rows on open.
    private void OnEnable() {
        showSettings();
    }

    //Lowers music volume by one step (10%).
    public void musicDown() {
        changeVolume(audioHandler.Channel.Music, -1, musicRow);
    }

    //Raises music volume by one step (10%).
    public void musicUp() {
        changeVolume(audioHandler.Channel.Music, 1, musicRow);
    }

    //Lowers sfx volume by one step (10%).
    public void sfxDown() {
        changeVolume(audioHandler.Channel.SFX, -1, sfxRow);
    }

    //Raises sfx volume by one step (10%).
    public void sfxUp() {
        changeVolume(audioHandler.Channel.SFX, 1, sfxRow);

    }

    //hides settings panel and shows controls panel.
    public void showControls() {
        settingsPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    //hides controls panel and shows settings panel.
    public void showSettings() {
        settingsPanel.SetActive(true);
        controlsPanel.SetActive(false);

        refreshRow(musicRow, audioHandler.Channel.Music);
        refreshRow(sfxRow, audioHandler.Channel.SFX);
    }

    //Passes the volume change to the audio handler, which saves it
    //and then redraws the relevant row.
    private void changeVolume(audioHandler.Channel channel, int change, VolumeRow row) {
        audioHandler audio = audioHandler.Instance;

        if (audio == null) {
            Debug.LogError("Add the audio prefab to the scene.", this);
            return;
        }

        audio.changeVolume(channel, change);
        refreshRow(row, channel);
    }

    //Converts saved steps into a percentage, and fills the blocks in
    //from left to right based on said percentages.
    private void refreshRow(VolumeRow row, audioHandler.Channel channel) {
        int step = audioHandler.getStep(channel);
        int percent = step * 100 / audioHandler.maxStep;
        row.percentage.text = $"{percent}%";

        for (int i = 0; i < row.blocks.Length; i++) {
            row.blocks[i].color = i < step ? filledColor : emptyColor;
        }
    }
}