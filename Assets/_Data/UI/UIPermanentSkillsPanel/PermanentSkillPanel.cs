using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PermanentSkillPanel : SlotCtrl
{
    public virtual void SwitchObjActive()
    {
        foreach (Transform child in transform)
        {
            ModelDefault modelDefault = child.GetComponent<ModelDefault>();

            if (modelDefault == null)
            {
                PermanentSkillModel permanentSkillModel = child.GetComponent<PermanentSkillModel>();
                permanentSkillModel?.SetActiveCanvasGroup(false);
                continue;
            }
            modelDefault.SetActiveImage(false);
        }
    }
    
}
