using NightOfTheCrabs.World;
using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs;

public static class Story
{
    internal static void TitleSequence()
    {
        TypeWriteLine("\t\tNight of the Crabs!");
        TypeWriteLine(
@"
                                      ...----:.                                                                  
                                  .:=*+=-.-==++#*.                                                               
                               .-+=:            :*-                                                              
                             :+=.    .::-===-    .+=                                                             
                           :+-    :=+****++**+-:.:=+.                                                            
                         :+:   .=*##*##%@%#*****#**+.                                                            
                  ..   .*:   :=*###%@@*-         -#*   :+                                                        
                 -%****=   :+*###%@%=             .#   =@:                                                       
                .+%%%=   .=*###%@%-                   .=+:                                                       
               =%%#*.   -=#%*#%@*                     .-+:                                                       
             .*+%#=.  .-+#%**%@*.                    .- *:                  .:-:::..                             
            =+#%%-    -+#@*+%@#.                    .+ -*.                -*++=*+=*+++#*#+*..                    
            *%-%+    .=*%#+#@@-                  .:*+.*%-               -#-..:        ---*%#+.                   
           *%%%%:    -+*%+*@@%:             .=+%%*-: #%-               :#-     -#%#*-    .=%%*.                  
          :###%%:    +#%#+%@@%=         .:+%+=**-   -*-               .++.  .+###***#*.  .-%%%%:                 
         :#+#*%@*. .+%@%+*@@@@#.        .-*+=+*+ :=**                .=+::*+=::-=+#%*==. -#%%*:.                 
        -  #%%%%%*=+#@@%=*@@@%%+. .. .--:=+=-. =%%%-                 :#+*-        =@%###%@%%%#-                  
        =%%%%%%%%%*#@@@%#@@%%@@@*=*%%#+++:   =#@%-                   .*:    ..-+=+#%@%%%%%%*%=..                 
         +%%%%%%%%%%%%%%@%%##+=+++-+-.    -+%@#.                     --  -##+%##**#@%%%%%%%%%*-.                 
        =%%%%%%%%%%%%%%%%%%=           +*%%%+                           +*##+     -%%%%%%%%%%%==.                
      =++%%%%%%%%%%%%%%%%@*:       -*#%@%=                             :**  :+*+==*%%%%%%%%%%%%%#.               
      =+-%%%%%%%%%%%%%%%%@#-    =*%@@%-                                =*--   %@@%%%%%%%%%%%#%##=.               
    -##%%%%%%%%%%%%%%%%%%@%-.---+#%%                                   :+     ++%%%%%%%%%%%%%%%%-                
   +%%##%*%%%%%%%%%%%%%%%%@@%###%@#                                           +#%%%%%%%%%%##*#%#+:               
  .#++%%%**%%%%%%%%%%%%%%%%%%@@@@:       .+%%%%%%####**--::=*+.                .%%%%%%%%%%#%%%%%%#.              
  *%%%%%%%%%%%%%%%%%%%%%%%%%%%+-.    :+.:#-+#%%%%%%%%%%%%%%**%#%%%%%%%%%%%-      :+#%%%%%%%**+%%%%%%*            
 .+*##%**%%%%%%%%%%%%%%%%%%%%*%%##*:*#%%%=.    #%%%+#%%%%%%%%%%%%%%%%%%%%%%#+.*-  :%%%%%%%%##%%%%%%#             
*%#:#%%%%%%%%%%%#++##*%##   .%%-=%%%% :++:=-..-.:..-..+%%%%%%%- =#%%*. +%%%%%%%%#%%%%%%%%%%%%%%%%%%%%=           
%==:%%%%#%%%%%%%%%%%%%+.  +%%%%%%%%+::=%@#+--%@@@@+#-:...:#%+.*= ..=#+.  ::#%%%%%%##%%%%%%*%%%%%%%*-:%%+         
.#=%%%#+*%%%%***##%%%%#%%%%=:+=-++:.=.%%-.-@=...**..#==.........==..:**%%%%%%%%%+%*#%%%%%%%%%#=..#%%.            
:*%%%%%*+###%%%**-+#*#*#%%%%%*:-...+.*.#* :*-:=*+.#..+=....:.....#*##*+%%%=%--%+:+-:=+%#%#*---.-%%%%.            
#%#-*%%%%%%*+#**-==:..+%.=*%%%%%+=-.+...+#####%=+++-:**.....:.=%##=:::=-+:..%:.+:--=--*%%####***%%*              
   .#%%%%@%#*#++-...--.....:*-*%%%#++:.++*##%#=.:-:#*-=......*=+=..%*..........:::-=++#%%%%#*@*:**               
  -#%%-. =#%%%%%#+=-.=..-....=--+**%:***#%**%##**-%++=+.:.-=-##%=....-....*%..+=+*#*#%%+..-#*.                   
             =%#%#*====......=:+-:-*#=-#####**##=+#++*..--..:#+*:=::.=*+.=##-==*#%%+-...=*#%=                    
                 :+=-:..:%...*=:.-+*#*=:.=+=:=-:=...-=:...:.::#+:=*+-=**+=++++*#%+:---=-..:#@#.                  
           .=*+*+:=%#*+=-.=--=*+==-+%*+--:....-.......::-==...++**====++**##=-.:-:......:-+**==.  -.             
         .#**=*++=-=*%#+*=*=-=+===++*%=+***#+===-=====-.:...-=-+*#**+*#**#*+++++==-==++=++-#-:+#.-#*-.           
        =-. .*+--+=::+**#+**+++*****#*==:......==::.......:-.-++++*%@%#+..-=#+=*++=++-*+++**=..=**%*+:*          
      .=-=+=*%%*=-:..:-++***#*++*#%%%*++++--==*##+**#*+=-==-.++:-:=%#*=. :... ...*+:::-=++*%+-.-**++==.:.        
     .=+=-==*..+==+*-.:-.-**+*##+:-*=#*=+=..::...-++-::.....:.:==++##*#*+++=+++=+*--=+*+*#%%#-..+*#%-=:-+-       
     -+--=*+ .==-*+--**-...-+-.-:..:-:#*+*+*#**+==-+*=-:::-=--=-=-==-+##*==---%%##*+=**-:=*+#*=-+++%*+*=+++-     
     :..=#=  -+-=+*#*=+#*==%==---=+++**%#%*==----===%*=+==-:.-.-:-=+=*##*=+#*#**#*++##*##--=#=:.-= -#**.:=**.    
   .*-:=**   =.*++=..:*###*%+#*+*#*==-:+%+*###****#%#%%%###*==++====+*%%*:..=#++=+**#%*====**=:--+.  -#=.::::    
   .=.-++   .#.:=+.   .++#*%###+===--=**#*+*#%%#%@#*#*+=+*=-=++=#%#*##**+++==----=+==-::=++%#++-.++-  :++*#+-=.  
  +*:-=*=   #*=+=+.   +--.=*###+++=+*%%#+++##*=+*#%@#+-+##+=*#-::.-+%*+=-.-#+++**##+=+**#-.:#++-.=*-+. =+.-+==+  
  =-===+=   =--+#*-  +=:.=++===**++##%@***###+=**=:.     ........   :+#**=-+*:+***%#*#**   -*+==+**+:* :*--+=.:+ 
  *. =**#-  -+-=#=  -+**-++-   .-.=+#%*%#**#%#**#                     :**+**@**-=+#%#++%. .**++*::++=:- =+=*+  -+
  .  :**+#.  = -#+. -+-=+*      ==++%.  .=###%%-                       .-#%@#*.   :#**:+:  *=+#+  +#*: = .*#%* . 
  .: =%%%%.  - =%%:::-*%+.      =###=.      .                                     .*%*.*   *###*.-#%%*--- .=*#=: 
  .= =#:.:   .=-%*:--*-.        -*#.                                               -%:.#   :*=*+:-+++%#.=    .*- 
   =:=#.      -.#: :-#          .=#                                                :#.+-     .+-:+:  :*#--    =* 
   .+=+.      .--= .-#           =*                                                -=-.      .=-=-     ++::   .* 
   -+-        -*: -#.           =.                                              .::        .-:=.      --.    +   
      .-=.       .=. :                                                           .-.         .:-.        :.      
         .                                                                                  .--.                 
                                                                                            ..                  ", 1, 10);
        TypeWriteLine("\t\tA text adventure based on the novel by Guy N. Smith");
    }

internal static void IntroText()
{
    TypeWriteLine(@"
You are Cliff Davenport - professor, botanist, and a man who has always trusted the sea to behave itself.

It is Monday, 19 June 1972. Shortly before seven you are in your laboratory, moving specimens of sea plants from the glass tanks to the drying racks, the small routine of a working morning. Ian and Julie are due at nine, back from their week on the Welsh coast, and Julie will make you something to eat the moment she steps through the door. You are vaguely hungry, and entirely unworried.

The morning wears on. Nine o'clock passes. Then ten. At first you are merely impatient; no doubt they lingered somewhere for a last night away and slept it off. By lunchtime the impatience has curdled into something colder. Your thoughts run to road accidents, and to the way Ian drives that old red MG of his, registration MNO 897, far too fast for narrow coast roads.

Shortly after three, the doorbell rings. Through the frosted glass: two blue uniforms.
A thin-faced sergeant steps over your threshold without being invited. A red MG sports car, MNO 897, has been found abandoned on Shell Island. Inside it, your nephew's clothing. And a young woman's. A search is still going on; the coastguards have helicopters up; they have found nothing. It appears that Ian and his lady friend were washed out to sea while bathing.

You sit down, and your whole body trembles. You say 'Impossible!' in a voice you barely recognise. And then, because you are who you are, you are on your feet again almost at once, thanking the sergeant and asking to be told the moment anything is found. The policemen leave visibly relieved. The professor, they agree, took the news admirably.
Inside the house, with your back against the closed door, you know what you know: you will never see either of them again.");
}

internal static void PostIntro()
{
    TypeWriteLine(@"
For three days the house holds its breath with you.
You do no work. You eat little. You smoke through an ounce of tobacco a day and sleep badly in the armchair, because the bedroom is where you last slept as a man with a family. You have been hardened to grief for years, but grief is not the problem. If they were dead, you could mourn them. It is the not knowing that gnaws at you, the possibility sitting in every silent hour like water rising in a lock.

Each morning you ring the police at Harlech. Each morning the answer is the same: the search goes on, everything that can be done is being done. When the inspector promises to telephone the moment there is news, you understand what the promise means. They are not hopeful.

And so, on Saturday morning, you stop waiting.
The suitcase comes out from under the bed and is packed in minutes - clothes, notebooks, whatever a sensible man takes to a coast he no longer trusts. The Cortina stands ready, the tank full; you could be in Llanbedr by tea-time. The prospect of action, of any kind, is a comfort, and your spirits lift for the first time in a week.

The mantel clock shows eight. Morning sun reaches across the living room, catching the telephone on the side table. The police did mention that the case has been referred somewhere above their heads; if this Commander Grisedale wants a word, he will have to ring before you leave.
The kitchen, the laboratory, the bedroom upstairs - a last morning's work before the road. You look once at the silent telephone, take a breath, and begin.");
}

    internal static string GrisedaleIncomingCall()
    {
        TypeWriteLine(@"
Is this the call you have been hoping for and yet feared the most? You lift the receiver.
'Clifford!' a deep voice at the other end of the line greets you. You recognize that voice instantly, it was that of Commander Grisedale, an old aquaintance of you.
'I have just heard the news about Ian and Julie, I am so sorry! I know you probably are worried sick right now, and you are already thinking about driving to Llanbedr yourself, but I want to hear what you know before you travel.'
You explain what little you have learned. Grisedale listens without interrupting You give him the address and phone number of the Llanbedr Hotel.
'Call me when you have any news at all,' he says. 'And keep your eyes open. Reports from the coast have been difficult to explain. I will do everything in my power
to support you, but I'm flying to Belgium tomorrow. Top level talks. Still, my secretary knows how to reach me.'
The line clicks dead. At least now you know you have someone to call on in should the need arise.");
        return string.Empty;
    }

    internal static void MilitaryArrest()
    {
        TypeWriteLine(@"
You settle the glasses on the nearest of the small aircraft, working the focus back and forth. Its lines are those of a jet shrunk to glider size, silent and predatory on the runway. You study the undercarriage carefully: two ordinary wheels, nothing more. No exotic landing gear, no secret device. Which means the prints out on the sand were made by something else entirely.

The thought has barely formed when a voice cuts through the grass behind you.
'Don't move.'
You turn your head. A man in uniform is kneeling barely five yards away, and what he holds is not a rifle but a compact automatic pistol, aimed steadily at your back. A second figure rises at your other side. You never heard either of them approach.
'On your feet. Slowly.'
There is nothing to be gained by arguing with a cocked pistol. You stand, and the walk to the gate is short and utterly silent. More uniforms appear from nowhere as you pass through the wire, falling in on either side of you, and every time you slow down something hard prods between your shoulder blades. On the beach, barely a few hundred yards away, families are pitching tents and playing games, unaware that anything at all is happening.
You are led to a squat, flat-roofed concrete building set apart from the huts. The door is unlocked, you are pushed over the threshold, and before you can get your bearings the door swings shut and the lock clicks home.");
TypeWriteLine("\nEnd of Chapter One.");
    }

    internal static string InterrogationAndRelease()
    {
TypeWriteLine(@"
The man behind the table asks your name, your profession, and why you were watching a restricted airfield. You tell him about Ian and Julie, and about the impossible tracks on the beach. He writes nothing down.

'This is wasting both our evenings,' you say. 'I am here because my nephew vanished. The police mentioned Commander Grisedale. Put me through to him; he can confirm why I am travelling.'

The officer studies you, then uses the telephone to reach Grisedale through the local switchboard. The Commander's voice is clipped but unmistakable. He confirms your account and tells the officer that you are expected in Llanbedr. The wait is long enough for the light beyond the wired window to fade. At last the officer returns. 'Commander Grisedale confirms your account. You are free to go, but you will speak to no one about what you saw inside this fence.'

'I saw nothing inside your fence,' you say. 'Only the outside of it.'

A jeep takes you back across the island and leaves you at Mrs Jones's guesthouse. In the lounge, a woman you have not met looks up from a paperback she is clearly not reading. Mrs Jones hurries over, hands wringing. 'Professor! Goodness me, we'd heard the military had taken somebody—'

'I'm back, Mum,' you say. 'And this time I'm staying out of trouble.' You are not at all sure that you mean it.");

World.World.ReleaseToHotelLounge();
GetCharacterKnowledge().Discover(KnowledgeType.HasGrisedaleContact);
return string.Empty;
    }

    internal static string CrabLanding()
    {
var patIsPresent = World.World.IsPatAtCurrentLocation;
World.World.AwardChapterPoints("witness-crab-landing", patIsPresent ? 6 : 4);
if (patIsPresent)
    GetCharacterKnowledge().Discover(KnowledgeType.PatSawCrabLanding);

TypeWriteLine(patIsPresent
    ? @"
The sun drops behind the headland and dusk comes up out of the sea like a slow tide. Pat has gone quiet beside you, her arm through yours, both of you watching the water go from silver to pewter to black.
Then she squeezes your arm. 'Cliff. Look at the sand.'
Not the water. The sand. The wet flats below you are moving. Shapes are rising out of them, dozens of them, then hundreds: crabs, but crabs the size of dogs, their shells dark and glistening, their legs whispering over the sand in a dry, scraping chorus. They pour out of the sea in a silent, scuttling flood."
    : @"
The sun drops behind the headland and dusk comes up out of the sea like a slow tide. Alone at the water's edge, you watch the sea go from silver to pewter to black.
Then you notice the sand.
Not the water. The sand. The wet flats below you are moving. Shapes are rising out of them, dozens of them, then hundreds: crabs, but crabs the size of dogs, their shells dark and glistening, their legs whispering over the sand in a dry, scraping chorus. They pour out of the sea in a silent, scuttling flood.");
TypeWriteLine(@"
'They're coming ashore,' you hear yourself say. 'Good God, they're coming ashore.'
Up the beach, near the cave, a lantern is swinging. Old Bartholomew is out with his sack, stooping over the tideline. You open your mouth to shout a warning.
What happens next happens too fast to stop and too slow to forget. The lantern swings wildly, once, twice. The old man straightens, turns, and the night swallows his cry whole. Then the lantern is down, and the scrabbling of a thousand legs rolls over the beach like rain.
");
TypeWriteLine(patIsPresent
    ? @"You are running before you have decided to run, Pat's hand locked in yours, but by the time you reach the cave there is no Bartholomew. There is only his sack, split and empty, and a wide drag-trail of dark marks leading down to the water.
You stand with Pat's shoulders shaking under your hands, both of you staring at the sea. Out on the black water, faint and far, the surface is still moving."
    : @"You run toward the cave, but by the time you reach it there is no Bartholomew. There is only his sack, split and empty, and a wide drag-trail of dark marks leading down to the water.
Alone, you stare out at the black water. Faint and far, the surface is still moving.");
TypeWriteLine(@"

End of Chapter Two.");
GetCharacterKnowledge().Discover(KnowledgeType.SawCrabLanding);
GetCharacterKnowledge().Discover(KnowledgeType.HasSeenCrabs);
return string.Empty;
    }

    internal static string ChapterThreeIntro()
    {
        AwardChapterPoints("begin-chapter-three", 1);
        TypeWriteLine(@"
You sleep badly, and wake to a morning that has no right to be so beautiful. Sunlight lies flat on the estuary, gulls are working the tide, and the sea off Shell Island looks exactly as innocent as it did before you knew better.
Downstairs the lounge smells of toast and Mrs Jones's gentle curiosity. Whatever you do today — the beach, the cave, the bookshelf in the common room — it had better add up to more than horror stories.
Somewhere out there is a thing that took your nephew. Last night it took old Bartholomew within sight of this house, and this morning the sea is smooth as glass and pretending nothing happened.

Chapter Three begins.");
        return string.Empty;
    }

    internal static string TalkToPatAfterAttack()
    {
        var knowledge = GetCharacterKnowledge();
        AwardChapterPoints("talk-to-pat-after-attack", 3);

        if (knowledge.HasDiscovered(KnowledgeType.PatSawCrabLanding))
        {
            TypeWriteLine(@"
Breakfast comes and goes, and neither of you eats much of it. Pat turns her cup slowly on its saucer, around and around, like something that can be steadied if it is kept moving.
'I keep seeing the lantern,' she says at last. 'How it went round and round. And then how it didn't.'
'I know,' you say. 'I saw it too.'
She sets the cup down. 'I should be on a train by now, Cliff. Any sane person would. My mother would be on two trains.' She looks up, and there is more iron in her face than there was yesterday. 'But I'm not going. Someone has to write down what we saw, and I don't trust anyone else to get it right.'
So you tell her the parts she did not see: the size of the prints, the numbers, the way every track led back into the water. She listens completely, without once blinking first.
'Then we need help,' she says. 'The sort that comes with a uniform and a budget. Who do you know who isn't going to laugh at you?'
You think of Commander Grisedale, who called you before you left London. You have his number in your notebook.");
        }
        else
        {
            TypeWriteLine(@"
'You look like a man who has seen something,' Pat says, marking her page with a receipt. 'Sit down before you fall down, and tell me.'
So you tell her about last night. The sand that moved. The shapes rising out of the flats, hundreds of them, each the size of a dog and built like a nightmare's arithmetic. The lantern going round and round, and then not going round at all. The wide drag-trail running from the cave mouth straight down into the sea, and nothing coming back up it.
She listens without interrupting. You would have expected disbelief; what you get instead is attention, total and unblinking.
'And the old man?' she asks quietly.
'He never came back. By the time we reached the water there was nothing left to follow.'
Pat folds her hands on the book. 'You're going back out there, aren't you?'
'I am. And I'd think better of it with help.'
'Then you have it,' she says. 'Whoever you need to convince, convince them. I've had a whole year of people telling me things are fine. I'd rather hear about monsters from someone who tells the truth.'");
        }

        knowledge.Discover(KnowledgeType.DiscussedAttackWithPat);
        return string.Empty;
    }

    internal static string GrisedalePhoneCall()
    {
        AwardChapterPoints("call-grisedale", 4);
        TypeWriteLine(@"
'Grisedale.' The voice is clipped, tired, and impatient with its own tiredness.
'Commander, it's Cliff Davenport. You asked me to call when I reached Llanbedr.'
'Yes, Professor. Go on, and be quick.'
Quickly, and as precisely as a report, you tell him: giant crabs off Shell Island; a man taken from the beach two nights ago; tracks three feet across; the Navy's weapons meaning nothing to them; the military's interest ending where the water starts.
There is a long silence on the line. Not the silence of disbelief, but the silence of a man doing arithmetic he does not like.
'Sizes. Numbers. Times and tides,' he says at last, and you give him all of it. 'Half my committee will say you're a crank, Professor. The other half will say you're a crank with a good tailor. But you do not sound like a man who has been drinking.'
'Then come and see for yourself.'
'I will. I can't promise more than a few days — things are moving in Europe and my desk grows its own weather. Until then: don't get yourself killed, don't go into the water, and don't talk to the press.'
The line clicks dead. A few days. You look out of the window at the bright, empty sea, and wonder what a few days will bring up with the tide.");

        GetCharacterKnowledge().Discover(KnowledgeType.CalledGrisedale);
        StartGrisedaleCountdown();
        return string.Empty;
    }

    internal static string GameOverSourceNotFound()
    {
        EndGame();
        TypeWriteLine(@"
The days slipped past, and when Grisedale finally came down the coast road, he found rumours instead of evidence: tracks washed away by the tide, a cave with cold embers, a book nobody had finished reading. He was a reasonable man, and reason had only one answer for what you could show him.
The attacks did not wait for anyone.
The Navy fought them through the summer, with guns, with mines, with fire, and paid for every yard of coastline in men and ships. In the end the coast could not be held. Llanbedr was evacuated, and after it the villages along the bay, one by one, until the maps were redrawn and the guidebooks stopped mentioning them.
Llanbedr stands empty today. The guesthouses have been given back to the gulls, and the tide comes and goes through the empty streets as it always did, patient, and keeping what it has taken.

                *  *  *

                THE SOURCE WAS NEVER FOUND

                    G A M E   O V E R");
        return string.Empty;
    }

    internal static string PlantTheBomb()
    {
        AwardChapterPoints("plant-explosive-charge", 8);
        TypeWriteLine(@"
The water closes over your head, and the world becomes a cold green room with one lamp for a sun.
You follow the base of the cliff until the black doorway of the big cave opens out of the rock. Your beam slides across pale stone and ribbon weed, across the marks your own last visit left in the silt. No movement. No eyes. Whatever sleeps, sleeps deep inside.
The charge is a flat disc of high explosive with a rubber pad on its face, twice the size of your fist and ugly with purpose. You press it to the rock at the narrowest point of the tunnel, hold it until the suction takes, and check the fuse with fingers that are steadier than you have any right to expect.
Then you swim, and you do not look back.
The shockwave meets you halfway up, a soft, enormous shove that flutters your ribs and fills the water with a single deep, felt-more-than-heard boom. When you break the surface, Pat is the first thing you see, and the relief on her face is worth the whole cold swim.
Grisedale's men confirm it by teatime, almost apologetically: the roof of the tunnel has come down, the outer cave with it. The caverns are sealed under a hillside of rock. 'Nothing could get out of those caves now,' the engineer says, and everyone nods, and Mrs Jones opens a second pot of tea, and for one whole evening the coast dares to feel safe.
It is almost full dark when the shouting starts.
Shapes are moving in the streets of the village. Big ones. They did not stay buried, because they never had to: somewhere beyond the big cave there was another tunnel, leading up and inland, and no one knew it was there. The things you buried are out in the open, and they are between the town and the sea.
The last battle for the coast has begun.");

        return string.Empty;
    }

    internal static string GrisingdaleParaquatPlan()
    {
        AwardChapterPoints("propose-paraquat-plan", 5);
        TypeWriteLine(@"
Grisedale looks like a man who has been reading the same report for an hour and is now reading it again. 'Tanks are useless. Mortars are useless. A man at the Ministry used the words ""nuclear option"" to me on the telephone, and I am not sure he was joking.'
'There is something,' you say. 'It has been sitting in front of us the whole time. In a shed. On a label.'
He looks up.
'Paraquat,' you say. 'Weedkiller. Every farm shop on this coast sells it. Read the back of a tin: poisonous to all life, absorbed straight through the skin, no antidote. These creatures breathe through gills - fine membranes, made for exchanging what the water carries. If the water carries paraquat, they will take it in the same way. Spray them with it and you are not fighting their shell any more. You are fighting their lungs.'
Grisedale is very still for a moment. Then he is on his feet and reaching for the telephone, and the man who answers at the county Farm Supplies is treated to the most polite burst of urgency you have ever heard.
'How soon can you have it down here? Today? Excellent. Yes - the sprayers as well. And whoever can fit a crop-spray rig to an aircraft. Thank you.' He puts the receiver down like a man laying down cards he knows will win. 'Well, Professor. Let us go and do some gardening.'");

        return string.Empty;
    }

    internal static string GrisingdaleDespair()
    {
        AwardChapterPoints("no-solution-without-paraquat", 5);
        TypeWriteLine(@"
Grisedale spreads his hands, and there is nothing in them. 'I have telephoned everyone there is to telephone. Guns, mines, fire - we have tried all of it, and all of it bounces off. Unless something occurs to you that has not occurred to me, Professor, all we can do is hold the line as long as we can and pray the sea takes them back.'
Outside, the night is full of engine noise and worse than engine noise.");
        return string.Empty;
    }

    internal static string SprayOperation()
    {
        AwardChapterPoints("spray-operation", 8);
        TypeWriteLine(@"
The aircraft is an agricultural crop-sprayer, patched and practical, with canisters of paraquat lashed down behind the seats and a rig that still smells of its last job on somebody's turnips. Pat is not allowed to come, and says so at length.
Then you are low over the coast, low enough to count the chimneys, and the great crabs are below you like a spilt cargo of boulders, pushing into the town.
'Spray!' you shout, and the nozzle opens.
A fine film drifts down, hanging in the air like the ghost of a fog. It settles on shells and legs and eyestalks, and the effect is nothing like gunfire. Nothing like fire. The creatures simply begin to falter, as if the evening had turned poisoned, as if the world itself had been salted. They turn. All of them, in one slow, shuddering collective decision, they turn towards the sea.
The strangest retreat in the history of warfare: a clicking, shambling tide going back down the way it came, the aircraft pacing it, spraying all the while, until the foremost waders are knee-deep, then chest-deep, then gone, and the water off Shell Island is quieter than it has been all summer.
What the paraquat does not finish, the sea finishes for them. By the next tide the great shapes are washing up along the sands, empty of menace at last, and the boys from the Ministry collect specimens with tongs and wheelbarrows and expressions of profound professional satisfaction.
In the evening there is tea at Mrs Jones's, and Grisedale permits himself one cigar, and Pat laughs at something you say, the first proper laugh since the lantern went out.
The accounts will be written by other people. Yours is shorter, and true: the answer was never going to come out of an armoury. It was sitting in a shed on a label, the whole time.

                *  *  *

                    T H E   E N D");
        EndGame();
        return string.Empty;
    }

    internal static string CoastOverrunEnding()
    {
        AwardChapterPoints("coast-overrun-ending", 8);
        TypeWriteLine(@"
The line breaks at dawn.
It breaks the way a sea-wall breaks, not all at once but everywhere at once, and after that there is no more line, only the road inland and the crowd upon it and the sound behind it that no one who heard it has ever managed to describe correctly.
Tanks go the way of the bathing huts. The artillery does what artillery does, and the tide of shells moves nothing that the tide of legs cannot climb over. Somewhere in the confusion of that morning there is a moment when you have Pat's hand in yours, and a moment after when the crowd surges, and it is not afterwards possible to say which things were lost on which side of it.
The evacuation worked to the west and failed to the north. The maps were redrawn a second time that year, and the guidebooks gave up on the bay entirely.
Whether Cliff Davenport and Pat Benson made the hills that night, no record tells. Some who came out said they saw a tall man and a red-haired woman helping an injured soldier onto a lorry, and some said nothing of the kind. The sea was asked, and kept its opinion.

                *  *  *

                THE COAST WAS LOST

                    G A M E   O V E R");
        EndGame();
        return string.Empty;
    }
}