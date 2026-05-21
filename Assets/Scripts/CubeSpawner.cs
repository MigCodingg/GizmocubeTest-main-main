using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    
    [Header("Root Octree Node Params")]
    [SerializeField] float Size;
    [SerializeField] Vector3 Pos;

    [Header("Spawnable Objects")]
    [SerializeField] GameObject StaticObject;
   // [SerializeField] int StaticObjectNum = 0;

   [SerializeField] GameObject movingSphere;   
   
    GameObject sphere;

   // Private varibles
    Octreenode rootNode;
    [SerializeField] Vector3 initialDir = new Vector3(0,1,0);
    
    void Start()
    {
        rootNode = new Octreenode(Pos,new Vector3(Size, Size, Size));
        initialDir.Normalize();
        
       
    }
    void Update()
    {
        
         if( Keyboard.current.eKey.wasPressedThisFrame)
        {
            Vector3 posPrefabs = Pos + 
                new Vector3(Random.Range(-Size*0.5f, Size*0.5f),
                 Random.Range(-Size*0.5f, Size*0.5f),
                 Random.Range(-Size*0.5f, Size*0.5f));
            
            

            rootNode.AddEntity(Instantiate(StaticObject, posPrefabs, Quaternion.identity));
            
           
        }
        
        if (Keyboard.current.pKey.wasPressedThisFrame && sphere == null)
        {
             Vector3 posPrefabs = Pos + 
                new Vector3(Random.Range(-Size*0.5f, Size*0.5f),
                 Random.Range(-Size*0.5f, Size*0.5f),
                 Random.Range(-Size*0.5f, Size*0.5f));
            
             sphere = Instantiate(movingSphere, posPrefabs, Quaternion.identity);
            
        }
        if(sphere != null)
        {
             
            float Speed = 0.2f;

             if(sphere.transform.position.y > Size * 0.5 + Pos.y || sphere.transform.position.y < -Size * 0.5 + Pos.y)
            {
                initialDir.y *= -Random.Range(1,9);
                
            }
              if(sphere.transform.position.x > Size * 0.5 + Pos.x || sphere.transform.position.x < -Size * 0.5 + Pos.x)
            {
                
                initialDir.x *= -Random.Range(1,9);
            }
            if(sphere.transform.position.z > Size * 0.5 + Pos.z || sphere.transform.position.z < -Size * 0.5 + Pos.z)
            {
                initialDir.z *= -Random.Range(1,9);
            }
             initialDir.Normalize();
             Debug.Log(initialDir);
             sphere.transform.position = sphere.transform.position + initialDir * Speed;

            
        }
        
    }
    void OnDrawGizmos()
    {
        rootNode?.DrawGizmos();

        
    }
}
