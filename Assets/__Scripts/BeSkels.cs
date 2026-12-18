using UnityEngine;
using static Dray;

public class BeSkels : Enemy, IFacingMover
{
    [Header("Inscribed: Skeletos")]
    public int speed = 2;
    public float timeThinkMin = 1f;
    public float timeThinkMax = 4f;

    [Header("Dynamic: Skeletos")]
    [Range(0, 4)]
    public int facing = 0;
    public float timeNextDecision = 0;

    private InRoom inRm;
    private Vector2 roomTransPos;

    protected override void Awake()
    {
        base.Awake();
        inRm = GetComponent<InRoom>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time >= timeNextDecision)
        {
            DecideDirection();
        }
        rigid.linearVelocity = directions[facing] * speed;
    }

    void DecideDirection()
    {
        facing = Random.Range(0, 5);
        timeNextDecision = Time.time + Random.Range(timeThinkMin, timeThinkMax);
    }

    public int GetFacing()
    {
        return facing % 4;
    }

    public float GetSpeed()
    {
        return speed;
    }

    public bool moving
    {
        get
        {
            return (facing < 4);
        }
    }

    public float gridMult
    {
        get
        {
            return inRm.gridMult;
        }
    }

    public bool isInRoom
    {
        get
        {
            return inRm.isInRoom;
        }
    }

    public Vector2 roomNum
    {
        get
        {
            return inRm.roomNum;
        }
        set
        {
            inRm.roomNum = value;
        }
    }

    public Vector2 posInRoom
    {
        get
        {
            return inRm.posInRoom;
        }
        set
        {
            inRm.posInRoom = value;
        }
    }

    public Vector2 GetGridPosInRoom(float mult = -1)
    {
        return inRm.GetGridPosInRoom(mult);
    }

    void LateUpdate()
    {
        Vector2 gridPosIR = GetGridPosInRoom(0.25f);

        int doorNum;
        for (doorNum = 0; doorNum < 4; doorNum++)
        {
            if (gridPosIR == InRoom.DOORS[doorNum])
            {
                break;
            }
        }
        if (doorNum > 3 || doorNum != facing)
        {
            return;
        }
        Vector2 rm = roomNum;
        switch (doorNum)
        {
            case 0:
                rm.x += 1;
                break;
            case 1:
                rm.y += 1;
                break;
            case 2:
                rm.x -= 1;
                break;
            case 3:
                rm.y -= 1;
                break;
        }

        if (0 <= rm.x && rm.x <= InRoom.MAX_RM_X)
        {
            if (0 <= rm.y && rm.y <= InRoom.MAX_RM_Y)
            {
                roomNum = rm;
                roomTransPos = InRoom.DOORS[(doorNum + 2) % 4];
                posInRoom = roomTransPos;
            }
        }
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if(collision != null)
    //    {
            
    //    }
    //}
}
