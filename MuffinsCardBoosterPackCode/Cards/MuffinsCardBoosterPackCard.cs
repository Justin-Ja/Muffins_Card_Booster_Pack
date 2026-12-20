using BaseLib.Abstracts;
using BaseLib.Extensions;
using MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

/// <summary>
/// This is the base class for your mod's cards, which is set up to load the card's images from your mod's resources.
/// When creating a card, right click the Cards folder and create a new file with the Custom Card template.
/// This will generate a class that extends this one.
/// You can also just create the class manually; just make sure to inherit from this class.
/// </summary>
public abstract class MuffinsCardBoosterPackCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{
    private string PoolFolder
    {
        get
        {
            string title = Pool.Title;
            return string.IsNullOrEmpty(title) ? "Other Cards" : $"{char.ToUpperInvariant(title[0])}{title[1..]} Cards";
        }
    }

    //Image size:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    //Stored under images/card_portraits/big/<PoolFolder>/, e.g. big/Ironclad Cards/card_name.png
    public override string CustomPortraitPath => $"{PoolFolder}/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190

    //Uses card_portraits/<PoolFolder>/card_name.png as image path. These should be smaller images.
    public override string PortraitPath => $"{PoolFolder}/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    public override string BetaPortraitPath => $"{PoolFolder}/beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
}