using GameDevTV.RTS.Commands;
using GameDevTV.RTS.Environment;
using GameDevTV.RTS.Units;
using UnityEngine;

[CreateAssetMenu(fileName = "Gather Action", menuName = "AI/Commands/Gather", order = 105)]
public class GatherCommand : ActionBase
{
    public override bool CanHandle(CommandContext context)
    {
        // _ is used to discard the GatherableSupply since its not needed besides for checking
        if (context.Commandable is Worker
            && context.Hit.collider != null
            && context.Hit.collider.TryGetComponent(out GatherableSupply _))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public override void Handle(CommandContext context)
    {
        //Same as (Worker)context.Commandable
        Worker worker = context.Commandable as Worker;

        worker.Gather(context.Hit.collider.GetComponent<GatherableSupply>());
    }
}
