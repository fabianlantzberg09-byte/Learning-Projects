print('Von der Erde zum Saturn.')
geschwindigkeit = None
validation = False
weitermachen = True

# Funktion zum anzeigen der Gesamtzeit im Format j,mon,t,std,min,sek
def gesamt_zeit():
    sekunden = 1400000000 / geschwindigkeit * 3600
        
    jahre = sekunden // (365 * 24 * 60 * 60)
    sekunden = sekunden % (365 * 24 * 60 * 60)
        
    monate = sekunden // (30 * 24 * 60 * 60)
    sekunden = sekunden % (30 * 24 * 60 * 60)
        
    tage = sekunden // (24 * 60 * 60)
    sekunden = sekunden % (24 * 60 * 60)
        
    stunden = sekunden // (60 * 60)
    sekunden = sekunden % (60 * 60)
        
    minuten = sekunden // 60
    sekunden = sekunden % 60
    
    print('\nDeine gesamte Reisezeit beträgt:')
    print(f'{round(jahre)} jahre')
    print(f'{round(monate)} monate')
    print(f'{round(tage)} tage')
    print(f'{round(stunden)} stunden')
    print(f'{round(minuten)} minuten')
    print(f'{round(sekunden)} sekunden')

# Geschwindigkeit abfragen.
while weitermachen:
    try:
        geschwindigkeit = input('Wie schnell bewegst du dich? (km/h): ')
        geschwindigkeit = float(geschwindigkeit)
        validation = True
    except ValueError:
            print('Bitte gebe nur zahlen ein')
            choice = input('Willst du weitermachen? (ja/nein): ')
            if choice.lower() == 'ja':
                continue
            elif choice.lower() == 'nein':
                break
            elif not choice.lower() == 'ja' and not choice.lower() == 'nein':
                print('Bitte gib nur ja oder Nein ein')
                print('Das Programm wird beendet.')
                break
            
    # Falls die geschwindigkeit 0 ist.
    if geschwindigkeit == 0:
        print('Bitte gebe eine Geschwindigkeit höher als 0 ein.')
        choice = input('Willst du weitermachen? (ja/nein): ')
        if choice.lower() == 'ja':
            continue
        elif choice.lower() == 'nein':
            break
        elif not choice.lower() == 'ja' and not choice.lower() == 'nein':
            print('Bitte gib nur Ja oder Nein ein.')
            print('Das Programm wird beendet.')
            break
        
    # Nur falls alles richtig eingegeben wurde.
    if validation:
        reisezeit_h = 1400000000 / geschwindigkeit
        reisezeit_d = reisezeit_h / 24
        reisezeit_y = reisezeit_d / 365.25
        reisezeit_s = reisezeit_h * 3600
        choice_ges_zeit = input('Willst du die zusammengerechnete gesamt Zeit ehen? (Ja/Nein): ')
        if choice_ges_zeit.lower() == 'ja':
            gesamt_zeit()
        elif choice_ges_zeit.lower() == 'nein':
            print('Ok')
            print('')
        else:
            print('Bitte gib nur Ja oder Nein ein')
            print('Gesamzeit wird nicht angezeigt.')
            print('')
    
        print(f'\nDeine Reisezeit in Stunden: {round(reisezeit_h, 2)}')
        print(f'Deine Reisezeit in Tagen: {round(reisezeit_d, 2)}')
        print(f'Deine Reisezeit in Jahren: {round(reisezeit_y, 2)}')
        print('')
        
        # Weitermachen oder aufhören.
        choice = input('Willst du weitermachen? (ja/nein): ')
        if choice.lower() == 'ja':
            continue
        elif choice.lower() == 'nein':
            break
        elif not choice.lower() == 'ja' and not choice.lower() == 'nein':
            print('Bitte gib nur ja oder Nein ein')
            print('Das Programm wird beendet.')
            break

