using System;
using UnityEngine;
using UnityEngine.UI;

public class SkillUI : MonoBehaviour
{
    [SerializeField]Image image;
    [SerializeField]int slotIndex=-1;

    [SerializeField]SkillManager skillManager;
    SkillData currentData;

    [Obsolete("Obsolete")]
    void Awake()
    {
        if(image==null) image=GetComponent<Image>();
       
    }

    void OnEnable()
    {
        Refresh();
    }

    void Update()
    {
        Refresh();
    }

    void Refresh()
    {
        if(skillManager==null||image==null) return;
        int index=slotIndex>=0?slotIndex:transform.GetSiblingIndex();
        var list=skillManager.skillDataList;
        if(list!=null&&index>=0&&index<list.Count)
        {
            var data=list[index];
            if(data!=currentData)
            {
                currentData=data;
                image.sprite=data!=null?data.skillIcon:null;
                image.enabled=image.sprite!=null;
            }
        }
        else
        {
            if(currentData!=null||image.enabled)
            {
                currentData=null;
                image.sprite=null;
                image.enabled=false;
            }
        }
    }

    public void SetSlotIndex(int index)
    {
        slotIndex=index;
        Refresh();
    }
}
