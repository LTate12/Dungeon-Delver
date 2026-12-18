using System.Security.Cryptography;
using UnityEngine;

public class Dray : MonoBehaviour, IFacingMover
{
    static public IFacingMover IFM;
    public enum eMode { idle, move, attack, roomTrans }

    [Header("Inscribed")]
    public float speed = 5;
    public float attackDuration = 0.25f;
    public float attackDelay = 0.5f;
    public float roomTransDelay = 0.5f;

    [Header("Dynamic")]
    public int dir = -1;
    public int facing = 1;
    public eMode mode = eMode.idle;

    private float timeAtkDone = 0;
    private float timeAtkNext = 0;
    private float roomTransDone = 0;
    private Vector2 roomTransPos;

    private Rigidbody2D rigid;
    private Animator anim;
    private InRoom inRm;

    private Vector2[] directions = new Vector2[]
    {
        Vector2.right, Vector2.up, Vector2.left, Vector2.down
    };

    private KeyCode[] keys = new KeyCode[] {
        KeyCode.RightArrow, KeyCode.UpArrow, KeyCode.LeftArrow, KeyCode.DownArrow,
        KeyCode.D,          KeyCode.W,       KeyCode.A, KeyCode.S 
    };

    private void Awake()
    {
        IFM = this;
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        inRm = GetComponent<InRoom>();
    }

    // Update is called once per frame
    void Update()
    {
        //dir = -1;
        //if (Input.GetKey(KeyCode.RightArrow))
        //{
        //    dir = 0;
        //}
        //if (Input.GetKey(KeyCode.UpArrow))
        //{
        //    dir = 1;
        //}
        //if (Input.GetKey(KeyCode.LeftArrow))
        //{
        //    dir = 2;
        //}
        //if (Input.GetKey(KeyCode.DownArrow))
        //{
        //    dir = 3;
        //}

        //anim.SetInteger("dir", dir);

        //Vector2 vel = Vector2.zero;
        //if (dir > -1) vel = directions[dir];

        //rigid.linearVelocity = vel * speed;

        if (mode == eMode.roomTrans)
        {
            rigid.linearVelocity = Vector3.zero;
            anim.speed = 0;
            posInRoom = roomTransPos;
            if (Time.time < roomTransDone)
            {
                return;
            }
            mode = eMode.idle;
        }

        if (mode == eMode.attack && Time.time >= timeAtkDone)
        {
            mode = eMode.idle;
        }

        if (mode == eMode.idle || mode == eMode.move)
        {
            dir = -1;
            for(int i = 0; i < keys.Length; i++)
            {
                if (Input.GetKey(keys[i]))
                {
                    dir = i % 4;
                }
            }
            anim.SetInteger("dir", dir);

            if (dir == -1)
            {
                mode = eMode.idle;
            } else
            {
                facing = dir;
                anim.SetInteger("facing", facing);
                mode = eMode.move;
            }

            if(Input.GetKeyDown(KeyCode.Z) && Time.time >= timeAtkNext)
            {
                mode = eMode.attack;
                timeAtkDone = Time.time + attackDuration;
                timeAtkNext = Time.time + attackDelay;
            }

            //----------------------------------------

            Vector2 vel = Vector2.zero;
            switch (mode)
            {
                case eMode.attack:
                    //anim.Play("Dray_Attack_" + facing);
                    anim.SetTrigger("attackPressed");
                    break;
                case eMode.idle:
                    //anim.Play("Dray_Walk_" + facing);
                    anim.ResetTrigger("attackPressed");
                    anim.speed = 0;
                    
                    break;
                case eMode.move:
                    vel = directions[dir];
                    //anim.Play("Dray_Walk_" + facing);
                    anim.ResetTrigger("attackPressed");
                    anim.speed = 1;
                    break;
            }
            rigid.linearVelocity = vel * speed;
        }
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
                mode = eMode.roomTrans;
                roomTransDone = Time.time + roomTransDelay;
            }
        }
    }

    //------------------------
    public int GetFacing ()
    {
        return facing;
    }

    public float GetSpeed()
    {
        return speed;
    }

    public bool moving
    {
        get 
        {
            return (mode == eMode.move);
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
}
