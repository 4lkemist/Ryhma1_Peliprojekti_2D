using UnityEngine;




public class UIScriiiipt : MonoBehaviour
{

    [SerializeField] GameObject TextPanel;




    void OnEnable()
    {
        GameEvents.OnGameOverEvent += EnableGameOverPanel; // Subscribe to the event when the script is enabled
    }



    private void OnDisable()
    {
        GameEvents.OnGameOverEvent -= EnableGameOverPanel;

    }



    void EnableGameOverPanel()
    {
        TextPanel.SetActive(true);
    }


    /*
    Versio 1
    public class UIScriiiipt : MonoBehaviour
    {
        [SerializeField] Publisher publisher; // Reference to Player
        [SerializeField] GameObject TextPanel;




        void OnEnable()
        {
            if (TextPanel != null) publisher.OnPlayerCrashed += EnableGameOverPanel; // Subscribe to the event when the script is enabled
        }



        private void OnDisable()
        {
            if (TextPanel != null) publisher.OnPlayerCrashed -= EnableGameOverPanel; // Subscribe to the event when the script is enabled

        }



        void EnableGameOverPanel()
        {
            TextPanel.SetActive(true);
        }
    */
}

