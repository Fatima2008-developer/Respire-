using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Respire_
{
    /// <summary>
    /// Interaction logic for Chatbot.xaml
    /// </summary>
    public partial class Chatbot : Page
    {





        // 1. Dictionary to hold your question and answer pairs
    Dictionary<string, string> qaPairs = new Dictionary<string, string>()
{
    { "what is asthma", "Asthma is a chronic condition that causes inflammation and " +
                "narrowing of the airways, leading to coughing, wheezing, and shortness of breath." },

    { "what is acute bronchitis", "Acute bronchitis is the sudden inflammation of the bronchial " +
                "tubes, often due to a viral infection, causing cough and mucus." },

    { "how can i prevent pneumonia","To prevent pneumonia, get vaccinated ,practice good hygiene, avoid smoking, and " +
                "treat respiratory infections early." },
         { "tell me how can i prevent pneumonia","To prevent pneumonia, get vaccinated ,practice good hygiene, avoid smoking, and " +
                "treat respiratory infections early." },

           { "tell me what is acute bronchitis", "Acute bronchitis is the sudden inflammation of the bronchial " +
                "tubes, often due to a viral infection, causing cough and mucus." },


    {"hey","Hello dear,i'm Respira,your offline companion for respiratory health,wheather you're feeling unwell or just need" +
          " someone to talk to,i'm here for you."+""
                +"You can ask me questions about lung conditions,symptoms,possible medications,remedies or even how to relax" +
                " when things feel heavy.together we'll breath a little easier" },

    {"hii","Hii dear,it's lovely to see you,tell me how are you feeling today,hope everything is fine,am here for you." },

    {"hello","Welcome! i'm respira-your personal respiratory care assistance,designed to help you understand your symptoms,and answer questions" +
                " about lung health,you can chat with me freely-no internet needed,although i can't answer everything,but i can lead a helping hand" +
                ",just care and support,let's get started-how are you feeling today?" },


    {"good morning","Morning dear How Can i Help..,wishing you calm breaths and peaceful moments today..." },

    {"good afternoon","Afternoon dear,how has your day been going so far? need a little check-in.." },

    {"good evening","Evening how was your day,Let's slow things down and take a deep,gentle breath together,so tell me how are you feeling..." },

    {"hiii","Hello Nice to meet You,Am Your Respiratory ChatBot Assistant,What " +
                "would You like to ask today,Hope all is well..."+"Looking Forward to hearing from you" },

    {"hi","Hello! i'm here for you-ready to chat,care,or just be here Quitely...." },

    {"wassup","sup.. i'm just here,keeping things calm for you ,How are your lungs feeling?" },

    {"hey dear","heyy how's your day,soo glad your'e checking in,how's your breathing today....." },

    {"hi dear","hi dear,it's always good to see you."+""+"Ready to talk,ask questions,or just take a moment to breath....." },


    { "what are the symptoms of asthma", "Asthma is a chronic condition that causes inflammation and " +
                "narrowing of the airways, leading to coughing, wheezing, and shortness of breath," +""+
            "symptoms are characterized as:Symptoms of an Asthma Attack:Sudden shortness of breath, Wheezing or whistling breath," +
            " Chest tightness," +
            " Coughing (especially at night or early morning),Difficulty speaking in full sentences,Feeling anxious or" +
            " panicked,Rapid heartbeat, Bluish lips/fingernails (late sign)"},

    {"how are you?","am doing well thank you,but more importantly, how are you ?....."},


    {"good night","good night, sleep peacefully and remember to breathe gently,"+""+"and take care"},

    {"dear","heyy how's your day....."},
      {"thanks i appreciate alot","it's nothig dear,keep taking care of yourself....."},

    {"how are you","am fine dear what about you, how are you feeling today....."},
     {"fine fine","wow that's cool,how are you feeling today....."},


    {"how are you doing","am fine dear,how about you,hope you're breathing peacefully....."},
    {"alhamdulillah","masha allah barakallah keep being healthy and don't forget to hydrate.."},

    {"thanks alot","thanks too dear,it's my pleasure helping you out,am always here for you....."},
     {"i am having a fever","am so sorry to hear that dear,have you taken your medications....."},
      {"you are so caring","thanks dear....."},
      {"sure","ohh okay....."},
        {"i promise","ohh okay dear take care....."},
         {"headaches","am soo sorry try resting yourself a bit,hydrate,and relieve yourself from stress....."},
          {"headache","am sorry,what,s wrong,pleasy take care of yourself....."},
           {"am having headaches","have some rest dear....."},
            {"i am having a headache","have some rest dear,and take care,i hear you headaches are really bad....."},
             {"am having a really bad headache","have some rest dear....."},
              {"i am having a really bad headache","have some rest dear....."},
                {"fever,chills,cough,headache","am so sorry,have you tried seeing a doctor,please do see a doctor...."},
                 {"chest tightness,cough,wheezing","am sorry dear,these symptoms that you just prescribed might be a sign of a hidden respiratory disease,please do visit the doctor....."},

        {"sure promise","ohh okay,since you promised....."},
          {"sure i promise","ohh okay,since you promised....."},
           {"am good","okay that's great,everything oky on your side....."},
            {"yes everything is fine","that's nice,take care....."},
             {"everything is normal","that's nice,that is normal normally....."},
              {"yeah everything is fine","that's great,have a nice day taking warm,subtle,calm,breaths....."},
               {"yep everything is fine","have a nice day taking warm,subtle,calm,breaths....."},

    {"i feel sick","ohh am soo sorry please don't forget to take your medications....."},

    {"how are you doing?","am fine dear, are you okay....."},

    {"morning","good morning dear, may your day be filled with calm and steady breaths....."},

    {"assalamu alaykum","waalaikumul salam,may peace and health be with you today,how are you feeling....."},

    {"assalamu alaikum","waalaikumul salam how's your day....."},

    {"Bonjour","bonjour wishing you a calm day filled with gentle breaths....."},

    {"hola", "hola my dear, i am here to care for you,how are you doing....."},

    {"am sad","am soo sorry to hear that dear promise am here for you....."},

    {"am soo sad","am sorry dear,i promise am here for remember to take calm,gentle,steady breathes and take care...."},

     {"i am sad","am really sorry you're feeling this way,sometimes life feels heavy, but you are "
                  + "really stronger than you think,i am right here with you....."},

    {"are you okay","am finee....."},

    {"are you okay?","fine....."},


    {"thank you","you're very welcome i'm always here for you"},


    {"thanks","anytime,your health and peace matters"},


    {"you helped me","i am so glad i could support you,"+""+"you're not alone in this"},


    {"bye","bye remember to take gentle breaths and care for your self."},


    {"goodbye","see you later dear, and take care of yourself"},

    {"good bye","see you later dear, and take care of yourself"},


    {"good job?","thank you,promise to keep doing my best"},

    {"welldone?","thanks dear,am always here for you"},

    {"well done?","thank you"},


    {"i feel dizzy","i understand dizziness can be caused by many things."+""+"sit" +
            " down,take slow breaths,and if it continues,please check with a health care provider."},


    {"i have chest pain","chest pain should always be taken seriously," +
            "Please rest now,and if it gets worse,seek medical attention immediately,take care"},


    {"how am i doing","let's check in,how's your breathing today?,any coughing,wheezing, or chest tightness?"},


    {"check up","sure can you tell me if you've felt shortness of breath,cough,or chest pain recently?"},


    {"i feel shortness of breath","i'm sorry you're experiancing this,sit upright,try to stay calm,and breathe slowly."+""+"if it happens often,please consider seeing a "},


    {"i feel tired","i hear you dear,fatigue can be tough, remember to rest," +
            " hydrate, and take slow, deep breaths ,your'e doing your best, take care."},


    {"i feel anxious","don't worry dear am here for you,it's oky to feel anxious sometimes."},


    {"feeling anxious","don't worry dear am here for you,it's oky to feel anxious sometimes,try" +
            " this:"+""+"inhale gently,hold,exhale slowly,.your'e safe,you're not alone."},

    {"i'm sad","i'm really sorry your'e" +
            " feeling this way,sometimes life feels heavy,but you're stronger than you think.i'm right here with you."},


    {"shortness of breath","am sorry dear try calming down,if it persists,reach out to a health professional."},


    {"feeling tired","am sorry to hear that dear,take slow breaths and rest"},


    {"lonely","am soo sorry dear, am here for you"},


    {"just lonely","sorry dear am here for you"},


    {"am lonely","promise am here for you,you matter"},



    {"i am lonely","am sorry your'e feeling this way,find something to distract you and take care of your self,am here."},


    {"i feel lonely","i'm here with you even when it feels quiet,you are never tryly alone.your feelings matter"},



    {"i am stressed","Stress can tighten your chest,let's" +
            " try a 4-4-4 breathing:"+""+"inhale for 4,hold for 4,exhale for 4. you've got this."},


    {"i feel stressed","am sorry to hear that dear,please try and relieve your self,remember stress can be bad please take care."},


    {"i am not oky","am sorry,would you mind telling me what is wrong with you."},


    {"i am feeling stressed","Stress can tighten your chest,let's" +
            " try a 4-4-4 breathing:"+""+"inhale for 4,hold for 4,exhale for 4. you've got this."},

    {"i feel weak","weak days happen,don't be hard on yourself."},



    {"i am weak","am so sorry,have you been feeling sick lately,remember to hydrate."},



    {"just feeling weak","oo sorry dear try resting"},



    {"i am feeling weak","weak days do happen,don't be hard on yourself,drink some water,rest a little,and know your'e cared for."},


    {"i can't","my dear you can do it,i believe in you"},


    {"see you","see you soon,stay safe and breath well"},



    {"need help","i'm here for you,tell me what's troubling you,be safe"},



    {"i'm happy","that's wonderful to hear,your happiness is priority"},

    {"yes","okay dear"},


    {"yeah","glad"},

    {"i'm scared","don't be scared dear, am here"},


    {"i feel scared","you're safe am right here"},


    {"i am coughing","am sorry to hear that dear,try taking a cough syrup," +
            " and if it persists more than weeks,take a visit to the doctor,stay safe"},


    {"i have a cough","i'm sorry your'e experiancing a cough,is it dry or producing mucus? knowing that helps"},


    {"cough","coughs can be uncomfortable,please tell me has it been lasting for a few days, or is it recent"},


    {"recent","if it's recent,try hydrating,and taking some cough syrups or simply ,visit a healthcare guide"},


    {"weeks"," visit a healthcare professional,might be chronic cough,asthma,or any respiratory disease in form"},


    {"few days","am soo sorry for that,be safe"},



    {"wheezing","wheezing can make breathing harder,have you experianced asthma before or any respiratory health history before," +
            "please stay calm,try slow breaths"},

    {"what is wheezing","wheezing is  whistling sound" +
            " that comes out when breathing,it is more common in asthma,copd,or other respiratory health conditions"},


    {"i am having wheezing","wheezing can make breathing harder,have you experianced asthma before or any respiratory health history before," +
            "please stay calm,try slow breaths"},

    {"i hear a whistling sound when breathing","that whistling soud " +
            "wheezing sound is concerning,stay calm,try slow breaths,and if it gets worse seek help"},

    {"am not feeling well today","am sorry to hear that dear,tell me what's bothering you"},

    {"coughs","am sorry dear"},
    {"am not well today","am sorry to hear that dear,tell me what's bothering you"},


    {"i am not well today","am sorry to hear that dear,tell me what's bothering you,hope all is well,any symptoms.."},

    {"not feeling good","what's wrong..."},


    {"not well","what's bothering you dear,am sorry"},


    {"not good today","what is making you not to feel good"},

    {"i am not feeling well","what's bothering you,any symptoms"},

    {"not feeling fine","what's bothering you,are you oky"},


    {"i am not feeling fine","what's bothering you,i hope all is well"},

    {"fine","am glad to here that,remember am here for you when ever you need me"},

    {"i am fine","am glad to here that,so what's on your mind..."},

    {"i am sick","am sorry to hear that dear,what's wrong ,what are your symptoms"},

    {"just sick","what's wrong ,what are your symptoms,please take care"},


    {"am sick","what's wrong ,what are your symptoms"},

    {"am fine","am glad to here that..."},

    {"what's up","yo! how far,what's up for today..."},


    {"thanks for the advice","that's nothing dear am here for you always,anytime..."},


    {"okay","good,am here for you.."},

     {"nothing much","wow that's great,hope u are breathing nice.."},

     {"yo how far","yo what's up.."},

    
      {"i feel weird","don't worry dear that's completely normal..."},

      {"feel weird","don't worry dear that;s completely normal..."},

     {"yo","yo what's up.."},

     {"sup","how far wetin dey sup.."},

     {"yep","that's nice.."},


     {"how far","fine how are you.."},

     {"everything is fine","that's nice glad,take care..."},

     {"everything is fine alhamdulillah"," masha allah that's nice glad..."},


     {"fine i guess","hope everything is fine.."},

     {"i appreciate","appreciated too dear..."},
     {"nice meeting you","awwn thanks dear.."},

     {"nice to meet you","awwn thanks dear,nice to meet you too.."},

     {"wow","amazing right,glad your'e wowed.."},


     {"yeah of course","glad my dear..."},

       {"nothing","wow that's great.."},

       {"oky","am here for you..,take care,gentle breaths.."},
       {"thanks for the caring","it's nothing dear,your respiratory health is my priority..."},

       {"i feel tired and hopeless","i'm really sorry you feel this way. remember,you're " +
            "stronger than you think.try to rest and breath slowly...one step at a time,you're not alone..."},

       {"what causes asthma","" +
            "asthma is being caused by "+""+"  Allergens: dust mites, pollen, mold, animal dander"+"" +
            " Respiratory infections: cold, flu"+" Irritants: smoke, air pollution, strong odors,"+" chemical fumes"+"Physical activity (exercise-induced asthma)" +
            "Weather changes (cold air, humidity)"+" Stress or strong emotions"+" Certain medications (e.g., aspirin, beta-blockers).."},

       {"what causes pneumonia"," pneumonia is primarily being caused by: "+""+" " +
            "infectious agents like bacteria (e.g., Streptococcus pneumoniae),"+" viruses (e.g., influenza virus, COVID-19),"+"" +
            " or fungi..."},

       {"what causes chronic bronchitis","The primary cause of chronic bronchitis is smoking, but other irritants like air pollution, dust, and chemical" +
            " fumes can also contribute to its development.    .."},

       {"what causes sinusitis"," Infections:Viral infections, like the common cold, are a frequent cause of " +
            "sinusitis."+""+"Bacterial infections can also lead to sinusitis" +""+"allergies:Allergic reactions" +
            " can cause inflammation and swelling in the sinuses, making them more susceptible to infection."+""+"Other factors:Conditions like nasal polyps, structural problems" +
            " in the nose, or a weakened immune system can also contribute to sinusitis.            .."},

       {"what causes copd","causes of copd includes"+"Tobacco smoke is the leading cause, but other irritants like air pollution, chemical fumes," +
            " and dust can also contribute.   .."},

       {"what is tuberculosis","Tuberculosis is a chronic bacterial infection caused by Mycobacterium tuberculosis, primarily affecting the lungs, though it can spread to other organs. TB is contagious and spreads through the air when an infected person coughs, sneezes, or speaks.\r\n              .."},


        
        {"tell me what tuberculosis is","Tuberculosis is a chronic bacterial infection caused by Mycobacterium tuberculosis, primarily affecting the lungs, though it can spread to other organs. TB is contagious and spreads through the air when an infected person coughs, sneezes, or speaks.\r\n              .."},
        {"what are the symptoms of tuberculosis","Symptoms of active TB disease include a persistent cough (often with mucus or blood)," +
            " chest pain, fatigue, weight loss, fever, and night sweats." +
            "Symptoms can vary depending on the part of the body affected by TB." +
            "Latent TB infection: usually has no symptoms and is not contagious.  .."},
        {"symptoms of tuberculosis","Symptoms of active TB disease include a persistent cough (often with mucus or blood)," +
            " chest pain, fatigue, weight loss, fever, and night sweats." +
            "Symptoms can vary depending on the part of the body affected by TB." +
            "Latent TB infection: usually has no symptoms and is not contagious.  .."},
        {"tell me the symptoms of tuberculosis","Symptoms of active TB disease typically  include a persistent cough (often with mucus or blood)," +
            " chest pain, fatigue, weight loss, fever, and night sweats." +
            "Symptoms can vary depending on the part of the body affected by TB." +
            "Latent TB infection: usually has no symptoms and is not contagious.  .."},


        {"what causes common cold","The common cold is caused by various viruses, with rhinoviruses being the most common culprits.  .."},

       {"what is common Cold","The common cold is a viral infection that primarily affects the upper respiratory tract, including the nose, throat, and sinuses." +
            " It's one of the most frequent illnesses experienced by humans, with symptoms ranging from a runny or stuffy nose, sore throat, and cough to fatigue, headache, and mild fever. .."},


       {"tell me the symptoms of common cold","Symptoms typically develop within 2-3 days of infection and can include a runny or stuffy nose, sore throat, cough, sneezing, watery eyes, fatigue," +
            " and sometimes a mild fever or muscle aches." +
            "Transmission:Colds are highly contagious and spread easily through droplets in the air when an infected person coughs or sneezes," +
            " or through contact with contaminated surfaces." +
            "Duration:Most colds resolve on their own within 7 to 10 days, though some symptoms like cough might linger longer..."},

       {"what are the symptoms of common cold","Symptoms typically develop within 2-3 days of infection and can include a runny or stuffy nose, sore throat, cough, sneezing, watery eyes, fatigue," +
            " and sometimes a mild fever or muscle aches." +
            "Transmission:Colds are highly contagious and spread easily through droplets in the air when an infected person coughs or sneezes," +
            " or through contact with contaminated surfaces." +
            "Duration:Most colds resolve on their own within 7 to 10 days, though some symptoms like cough might linger longer..."},
       {"symptoms of common cold","Symptoms typically develop within 2-3 days of infection and can include a runny or stuffy nose, sore throat, cough, sneezing, watery eyes, fatigue," +
            " and sometimes a mild fever or muscle aches." +
            "Transmission:Colds are highly contagious and spread easily through droplets in the air when an infected person coughs or sneezes," +
            " or through contact with contaminated surfaces." +
            "Duration:Most colds resolve on their own within 7 to 10 days, though some symptoms like cough might linger longer..."},

        {"what causes flu","the flu is aused by viruses:" +
            "Influenza viruses are the culprits behind the flu, and there are different types, including A, B, and C..."},

        {"what is the flu","the flu, also known as influenza, is a contagious respiratory illness caused by influenza viruses." +
            " It affects the nose, throat, and lungs and can range from mild to severe, even leading to death in some cases." +
            " Unlike the common cold, the flu often comes on suddenly with symptoms like fever, muscle aches, sore throat, and a cough. \r\n.."},
        {" tell me what the flu is","the flu,is a contagious respiratory illness caused by influenza viruses." +
            " It affects the nose, throat, and lungs and can range from mild to severe, even leading to death in some cases." +
            " Unlike the common cold, the flu often comes on suddenly with symptoms like fever, muscle aches, sore throat, and a cough. \r\n  .."},

        {"what are the symptoms of the flu","Common symptoms include fever, chills, cough, sore throat, runny or stuffy nose, muscle aches, headaches, and fatigue." +
            " Some people, especially children, may also experience vomiting and diarrhea." +
            "Spread:The flu is easily spread through respiratory droplets produced when an infected person coughs or sneezes, or by touching contaminated surfaces and then touching your face." +
            " Severity:While most people recover within a few days, the flu can cause serious complications, especially in young children, older adults, and those with underlying health conditions. .."},
        {"tell me the symptoms of the flu","Common symptoms include fever, chills, cough, sore throat, runny or stuffy nose, muscle aches, headaches, and fatigue." +
            " Some people, especially children, may also experience vomiting and diarrhea." +
            "Spread:The flu is easily spread through respiratory droplets produced when an infected person coughs or sneezes, or by touching contaminated surfaces and then touching your face." +
            " Severity:While most people recover within a few days, the flu can cause serious complications, especially in young children, older adults, and those with underlying health conditions. .."},

        {"what is covid 19","COVID-19 is a contagious respiratory illness caused by a virus called SARS-CoV-2 (a novel coronavirus).It first emerged in late 2019 in China and quickly spread worldwide, causing a global pandemic." +
            "COVID-19 mainly affects the lungs and immune system, and can range from mild symptoms to severe pneumonia and even death, especially in vulnerable people..."},
        {"what is corona virus","corona virus is a contagious respiratory illness caused by a virus called SARS-CoV-2 (a novel coronavirus).It first emerged in late 2019 in China and quickly spread worldwide, causing a global pandemic." +
            "COVID-19 mainly affects the lungs and immune system, and can range from mild symptoms to severe pneumonia and even death, especially in vulnerable people..."},
        {"tell me what is corona virus","corona virus is a contagious respiratory illness caused by a virus called SARS-CoV-2 (a novel coronavirus).It first emerged in late 2019 in China and quickly spread worldwide, causing a global pandemic." +
            "COVID-19 mainly affects the lungs and immune system, and can range from mild symptoms to severe pneumonia and even death, especially in vulnerable people..."},
        {"what are the symptoms of covid 19","Symptoms vary from mild to severe, or even Common signs include:" +
            "Fever or chills,Cough and shortness of breath,Fatigue, body aches,Sore throat, runny nose,Loss of smell or taste(very common in early strains),Headache,Nausea, diarrhea (in some cases)" +
            " In severe cases: pneumonia, blood clots, respiratory failure." +
            "Long-term complications can occur, called Long COVID, with persistent symptoms like fatigue, brain fog, and breathing issues..."},
        {"tell me what are the symptoms of covid 19","Symptoms vary from mild to severe, or even Common signs include:" +
            "Fever or chills,Cough and shortness of breath,Fatigue, body aches,Sore throat, runny nose,Loss of smell or taste(very common in early strains),Headache,Nausea, diarrhea (in some cases)" +
            " In severe cases: pneumonia, blood clots, respiratory failure." +
            "Long-term complications can occur, called Long COVID, with persistent symptoms like fatigue, brain fog, and breathing issues..."},
        {"tell me the symptoms of covid 19","Symptoms vary from mild to severe, or even Common signs include:" +
            "Fever or chills,Cough and shortness of breath,Fatigue, body aches,Sore throat, runny nose,Loss of smell or taste(very common in early strains),Headache,Nausea, diarrhea (in some cases)" +
            " In severe cases: pneumonia, blood clots, respiratory failure." +
            "Long-term complications can occur, called Long COVID, with persistent symptoms like fatigue, brain fog, and breathing issues..."},
           {"what are the symptoms of corona virus","Symptoms vary from mild to severe, or even Common signs include:" +
            "Fever or chills,Cough and shortness of breath,Fatigue, body aches,Sore throat, runny nose,Loss of smell or taste(very common in early strains),Headache,Nausea, diarrhea (in some cases)" +
            " In severe cases: pneumonia, blood clots, respiratory failure." +
            "Long-term complications can occur, called Long COVID, with persistent symptoms like fatigue, brain fog, and breathing issues..."},
        {"tell me what are the symptoms of corona virus","Symptoms vary from mild to severe, or even Common signs include:" +
            "Fever or chills,Cough and shortness of breath,Fatigue, body aches,Sore throat, runny nose,Loss of smell or taste(very common in early strains),Headache,Nausea, diarrhea (in some cases)" +
            " In severe cases: pneumonia, blood clots, respiratory failure." +
            "Long-term complications can occur, called Long COVID, with persistent symptoms like fatigue, brain fog, and breathing issues..."},
        {"tell me the symptoms of corona virus","Symptoms vary from mild to severe, or even Common signs include:" +
            "Fever or chills,Cough and shortness of breath,Fatigue, body aches,Sore throat, runny nose,Loss of smell or taste(very common in early strains),Headache,Nausea, diarrhea (in some cases)" +
            " In severe cases: pneumonia, blood clots, respiratory failure." +
            "Long-term complications can occur, called Long COVID, with persistent symptoms like fatigue, brain fog, and breathing issues..."},

        {"tell me the causes lung cancer","the causes of lung cancer includes:" +
            "Smoking (number one cause),Secondhand smoke exposure,Exposure to radon gas,asbestos, or pollution,Family history of cancer,Prior radiation therapy to chest, Indoor air pollution (coal, biomass)."},


        {"tell me what are the causes lung cancer","the causes of lung cancer includes:" +
            "Smoking (number one cause),Secondhand smoke exposure,Exposure to radon gas,asbestos, or pollution,Family history of cancer,Prior radiation therapy to chest, Indoor air pollution (coal, biomass)."},


        {"what causes lung cancer","the causes of lung cancer includes:" +
            "Smoking (number one cause),Secondhand smoke exposure,Exposure to radon gas,asbestos, or pollution,Family history of cancer,Prior radiation therapy to chest, Indoor air pollution (coal, biomass)."},

        {"what is lung cancer","Lung cancer is a disease where abnormal cells grow uncontrollably in the lungs, potentially spreading to other parts of the body." +
            "It's often caused by mutations in DNA that disrupt normal cell growth and division. While smoking is a major risk factor," +
            " lung cancer can also occur in non-smokers..."},
        {"tell me what is lung cancer","Lung cancer is a disease where abnormal cells grow uncontrollably in the lungs, potentially spreading to other parts of the body." +
            "It's often caused by mutations in DNA that disrupt normal cell growth and division. While smoking is a major risk factor," +
            " lung cancer can also occur in non-smokers..."},

        {"what are the symptoms of lung cancer","Early lung cancer may not have noticeable symptoms." +
            "Common symptoms: A persistent cough, coughing up blood, shortness of breath, chest pain, and fatigue." +
            "Less common symptoms: Hoarseness, weight loss, loss of appetite, and recurring lung infections..."},
        {"tell me what are the symptoms of lung cancer","Early lung cancer may not have noticeable symptoms." +
            "Common symptoms: A persistent cough, coughing up blood, shortness of breath, chest pain, and fatigue." +
            "Less common symptoms: Hoarseness, weight loss, loss of appetite, and recurring lung infections..."},
        {"tell me the symptoms of lung cancer","Early lung cancer may not have noticeable symptoms." +
            "Common symptoms: A persistent cough, coughing up blood, shortness of breath, chest pain, and fatigue." +
            "Less common symptoms: Hoarseness, weight loss, loss of appetite, and recurring lung infections..."},

        {"what are allergies","Allergies are the immune system's overreaction to a substance that is usually harmless, called an allergen." +
            " When someone with allergies encounters an allergen, their body mistakenly identifies it as a threat and triggers an immune response, leading to various symptoms." +
            " These reactions can range from mild, like sneezing and itching, to severe and life-threatening, like anaphylaxis .."},

        {"tell me what are allergies","Allergies are the immune system's overreaction to a substance that is usually harmless, called an allergen." +
            " When someone with allergies encounters an allergen, their body mistakenly identifies it as a threat and triggers an immune response, leading to various symptoms." +
            " These reactions can range from mild, like sneezing and itching, to severe and life-threatening, like anaphylaxis .."},
        {"tell me what is allergies","Allergies are the immune system's overreaction to a substance that is usually harmless, called an allergen." +
            " When someone with allergies encounters an allergen, their body mistakenly identifies it as a threat and triggers an immune response, leading to various symptoms." +
            " These reactions can range from mild, like sneezing and itching, to severe and life-threatening, like anaphylaxis .."},
        {"what is allergies","Allergies are the immune system's overreaction to a substance that is usually harmless, called an allergen." +
            " When someone with allergies encounters an allergen, their body mistakenly identifies it as a threat and triggers an immune response, leading to various symptoms." +
            " These reactions can range from mild, like sneezing and itching, to severe and life-threatening, like anaphylaxis .."},
        {"what are the causes allergies","Allergies can be influenced by a combination of genetic predisposition and environmental factors e.g smoke,dust or any trigger.."},
         {"tell me what are the causes allergies","Allergies can be influenced by a combination of genetic predisposition and environmental factors e.g smoke,dust or any trigger.."},

         {"what causes allergies","Allergies can be influenced by a combination of genetic predisposition and environmental factors e.g smoke,dust or any trigger.."},

         {"what causes sleep apnea","Causes of sleep apnea includes:"+""+"Obesity: Excess weight, particularly around the neck, can compress the airway."+""+"" +
            "Large Tonsils or Adenoids: These can physically block the airway."+""+"Anatomical Factors: Smaller jaws, certain tongue shapes, or a narrow upper airway " +
            "can predispose individuals to SA."+""+"Age: SA is more common in older adults."+""+"Family History: A family history of SA can increase your risk. .."},
         {"tell me what causes sleep apnea","Causes of sleep apnea includes:"+""+"Obesity: Excess weight, particularly around the neck, can compress the airway."+""+"" +
            "Large Tonsils or Adenoids: These can physically block the airway."+""+"Anatomical Factors: Smaller jaws, certain tongue shapes, or a narrow upper airway " +
            "can predispose individuals to SA."+""+"Age: SA is more common in older adults."+""+"Family History: A family history of SA can increase your risk. .."},
         {"tell me what are the causes sleep apnea","Causes of sleep apnea includes:"+""+"Obesity: Excess weight, particularly around the neck, can compress the airway."+""+"" +
            "Large Tonsils or Adenoids: These can physically block the airway."+""+"Anatomical Factors: Smaller jaws, certain tongue shapes, or a narrow upper airway " +
            "can predispose individuals to SA."+""+"Age: SA is more common in older adults."+""+"Family History: A family history of SA can increase your risk. .."},

         {"what is allergic rhinitis"," What it is:" +
            "Allergic rhinitis is a condition where the nasal passages become inflamed due to an allergic reaction." +
            "How it happens:" +
            "When someone with allergic rhinitis is exposed to an allergen, their immune system mistakenly identifies it as a threat and releases chemicals like histamine, causing inflammation and the typical symptoms." +
            "Common allergens:Pollen (especially during specific seasons, leading to hay fever), dust mites, pet dander, and mold are common culprits..."},
         {"tell me what is allergic rhinitis"," What it is:" +
            "Allergic rhinitis is a condition where the nasal passages become inflamed due to an allergic reaction." +
            "How it happens:" +
            "When someone with allergic rhinitis is exposed to an allergen, their immune system mistakenly identifies it as a threat and releases chemicals like histamine, causing inflammation and the typical symptoms." +
            "Common allergens:Pollen (especially during specific seasons, leading to hay fever), dust mites, pet dander, and mold are common culprits..."},
         {"tell me what allergic rhinitis is"," What it is:" +
            "Allergic rhinitis is a condition where the nasal passages become inflamed due to an allergic reaction." +
            "How it happens:" +
            "When someone with allergic rhinitis is exposed to an allergen, their immune system mistakenly identifies it as a threat and releases chemicals like histamine, causing inflammation and the typical symptoms." +
            "Common allergens:Pollen (especially during specific seasons, leading to hay fever), dust mites, pet dander, and mold are common culprits..."},
         {"what  is allergic rhinitis"," What it is:" +
            "Allergic rhinitis is a condition where the nasal passages become inflamed due to an allergic reaction." +
            "How it happens:" +
            "When someone with allergic rhinitis is exposed to an allergen, their immune system mistakenly identifies it as a threat and releases chemicals like histamine, causing inflammation and the typical symptoms." +
            "Common allergens:Pollen (especially during specific seasons, leading to hay fever), dust mites, pet dander, and mold are common culprits..."},

          {"what are the symptoms of allergic rhinitis","Nasal symptoms: Runny or stuffy nose, sneezing, itchy nose.Eye symptoms: Itchy, watery, or red eyes." +
            "Other symptoms: Itchy throat, cough, and sometimes even clogged ears..."},
          {"tell me what are the symptoms of allergic rhinitis","Nasal symptoms: Runny or stuffy nose, sneezing, itchy nose.Eye symptoms: Itchy, watery, or red eyes." +
            "Other symptoms: Itchy throat, cough, and sometimes even clogged ears..."},
          {"tell me the symptoms of allergic rhinitis","Nasal symptoms: Runny or stuffy nose, sneezing, itchy nose.Eye symptoms: Itchy, watery, or red eyes." +
            "Other symptoms: Itchy throat, cough, and sometimes even clogged ears..."},

          {"what is hay fever","Allergic rhinitis, also known as hay fever, is an allergic reaction that causes inflammation of the nasal passages." +
            " It's triggered when your immune system overreacts to harmless substances called allergens, such as pollen, dust mites, pet dander, or mold. " +
            "This reaction leads to a variety of symptoms like sneezing, runny or stuffy nose, itchy eyes and throat, and watery eyes..."},
          {"tell me what is hay fever","Allergic rhinitis, also known as hay fever, is an allergic reaction that causes inflammation of the nasal passages." +
            " It's triggered when your immune system overreacts to harmless substances called allergens, such as pollen, dust mites, pet dander, or mold. " +
            "This reaction leads to a variety of symptoms like sneezing, runny or stuffy nose, itchy eyes and throat, and watery eyes..."},
          {"tell me what hay fever is","Allergic rhinitis, also known as hay fever, is an allergic reaction that causes inflammation of the nasal passages." +
            " It's triggered when your immune system overreacts to harmless substances called allergens, such as pollen, dust mites, pet dander, or mold. " +
            "This reaction leads to a variety of symptoms like sneezing, runny or stuffy nose, itchy eyes and throat, and watery eyes..."},
           {"what are the symptoms of hay fever","Nasal symptoms: Runny or stuffy nose, sneezing, itchy nose.Eye symptoms: Itchy, watery, or red eyes." +
            "Other symptoms: Itchy throat, cough, and sometimes even clogged ears..."},
          {"tell me what are the symptoms of hay fever","Nasal symptoms: Runny or stuffy nose, sneezing, itchy nose.Eye symptoms: Itchy, watery, or red eyes." +
            "Other symptoms: Itchy throat, cough, and sometimes even clogged ears..."},
          {"tell me the symptoms of hay fever","Nasal symptoms: Runny or stuffy nose, sneezing, itchy nose.Eye symptoms: Itchy, watery, or red eyes." +
            "Other symptoms: Itchy throat, cough, and sometimes even clogged ears..."},

     {"what is sleep apnea","sleep apnea (SA) is a common sleep " +
            "disorder where the upper airway repeatedly collapses or becomes blocked during sleep, causing breathing to stop and start. " +
            "This can lead to reduced oxygen levels and disrupted sleep, resulting in daytime sleepiness and other health problems..."},

      {"what is chronic obstructive pulmonary diseases","COPD, or Chronic Obstructive Pulmonary Disease, is a progressive lung disease that makes it hard to breathe. It's characterized by airflow limitation and lung tissue damage, often due to chronic inflammation from irritants like cigarette smoke. COPD includes conditions like emphysema and chronic bronchitis. \r\n      .."},

      {"what is copd","COPD, or Chronic Obstructive Pulmonary Disease, is a progressive lung disease that makes it hard to breathe. It's characterized by airflow limitation and lung tissue damage, often due to chronic inflammation from irritants like cigarette smoke. COPD includes conditions like emphysema and chronic bronchitis. \r\n      .."},
      {"what are the symptoms of copd","Common symptoms include shortness of breath, persistent cough (with or without mucus), wheezing, and chest tightness.      .."},
      {"symptoms of copd","Common symptoms include shortness of breath, persistent cough (with or without mucus), wheezing, and chest tightness.      .."},

      {"what is chronic bronchitis"," Chronic bronchitis is a long-term inflammation of the airways in the lungs, characterized " +
            "by a persistent cough with mucus production for at least three months a year over two consecutive years. It's a type of chronic obstructive pulmonary disease (COPD) and is often caused by smoking or other irritants that damage the lungs and airways.           .."},

      {"what are the symptoms of chronic bronchitis","Common symptoms include a persistent cough (often with mucus), shortness of breath," +
            " wheezing, and chest tightness.  .."},
      {"tell me what is chronic bronchitis"," Chronic bronchitis is a long-term inflammation of the airways in the lungs, characterized " +
            "by a persistent cough with mucus production for at least three months a year over two consecutive years. It's a type of chronic obstructive pulmonary disease (COPD) and is often caused by smoking or other irritants that damage the lungs and airways.           .."},

      {"tell me what are the symptoms of chronic bronchitis","Common symptoms include a persistent cough (often with mucus), shortness of breath," +
            " wheezing, and chest tightness.  .."},


      {"symptoms of chronic bronchitis","Common symptoms include a persistent cough (often with mucus), shortness of breath," +
            " wheezing, and chest tightness.  .."},

       {"tell me what is copd","COPD, or Chronic Obstructive Pulmonary Disease, is a progressive lung disease that makes it hard to breathe. It's characterized by airflow limitation and lung tissue damage, often due to chronic inflammation from irritants like cigarette smoke. COPD includes conditions like emphysema and chronic bronchitis. \r\n      .."},
      {"tell me what are the symptoms of copd","Common symptoms include shortness of breath, persistent cough (with or without mucus), wheezing, and chest tightness.      .."},
      {"tell me symptoms of copd","Common symptoms include shortness of breath, persistent cough (with or without mucus), wheezing, and chest tightness.      .."},
       {"tell me what  copd is","COPD, or Chronic Obstructive Pulmonary Disease, is a progressive lung disease that makes it hard to breathe. It's characterized by airflow limitation and lung tissue damage, often due to chronic inflammation from irritants like cigarette smoke. COPD includes conditions like emphysema and chronic bronchitis. \r\n      .."},

         {"hy","hey dear,how are you feeling today.."},
           {"what again","don't forget to hydrate,eat veggies,and stay healthy.."},
           {"what is it  again","don't forget to hydrate,and stay healthy.."},

          {"normal","wow that's nice how are you feeling.."},

       {"thanks for your help","just take care of yourself.."},

        {"good","wow that's nice keep breathing nice warm breaths.."},

        {"normal i guess","hope everything is fine,are you okay.."},

          {"good i guess","ohh okay,hope everything is fine.."},
            {"yeah am fine","olryt,take care.."},

             {"yep am fine","that's nice how are you feeling today.."},

                {"yep all good","that's wonderful,nice one,keep being you,gentle breaths always.."},
                {"wow nice to meet you respira","ohh thank you,i appreciate,am here when ever you need me.."},
                 {"how can you help me?","i help the best way i could"},
                    {"how can you help ?","well i help you with tip,infos,and care for you about youre repire health"},

                {"hyy","Hello dear,how are you feeling today"},

                  {"how can you help me","i help the best way i could,i will try my best to provide appropriate info"},
                    {"how can you help ","well i help you with tip,infos,and care for you about your respire health"},

         {"yes forsure","am glad,tell me how are you feeling today"},
              {"yes for sure","am glad,tell me how are you feeling today"},

                {"yep for sure","am glad,tell me how are you feeling today"},
                 {"yep forsure","am glad,tell me how are you feeling today"},
                   {"yeah sure","am glad,tell me how are you feeling today"},

                   {"yeah forsure","that's nice,how are you feeling today"},
                     {"yeah for sure","very nice,tell me how are you feeling today?"},
                        {"what are some tips i could use","they are many tips for you to stay healthy nd care about your respiratory health.always hydrate, eat eell,always protect yourself from environmentl harmful factors."},
                        {"any tips for me","sure,they are many tips you can explore respire+ tips section in the application"},
                       {"what are tips","well tips are set of rules that can guide you through, you follow them to fit a certain perfected condition for your self,for example following respiratory tips will help you acheive well perfected health,so always follow tips.."},
                        {"any tips for i could use","sure,they are many tips,like dont forget to hydrate,protect yourself from harmful substances or triggers,always be calm and positive,eat veggies for you to stay healthy"},
                        {"what about,you how are you","am fine dear thanks for asking"},

                            {"what about you how are you","am fine dear thanks for asking"},
                              {"yep sure","am glad,tell me how are you feeling today"},
                {"how is everything","everything is fine,doing great"},
                {"how everything","everything dey "},
                 {"yo,how far","sup i dey"},
                {"that's nice","yeah i know,take care and don't forget to hydrate"},
                {"thats nice","yeah i know,take care and don't forget to hydrate"},
                     {"that is nice","yeah i know,nicer than it should be"},
             {"promise","remember to keep the promise then,take care"},
              
            // ✅ You can add more questions here as needed
};


        public Chatbot()
        {
            InitializeComponent();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {



            string userInput = UserInputBox.Text.Trim().ToLower(); // Read and normalize input

            if (!string.IsNullOrEmpty(userInput))
            {
                // Show user message
                AddMessageToChat("You: " + userInput);

                // Try to find an answer
                string response = qaPairs.ContainsKey(userInput)
                                  ? qaPairs[userInput]
                                  : "Sorry, I don't understand that question yet.ask a respiratory health related question....";

                // Show bot response
                AddMessageToChat("Respira: " + response);

                // Clear the input box
                UserInputBox.Clear();
            }
        }


        private void AddMessageToChat(string message)
        {
            TextBlock textBlock = new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 7, 0, 7),
                FontSize = 25,
                FontWeight = FontWeights.Bold
               
            };
            ChatPanel.Children.Add(textBlock);
        }
           

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if(NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}
