INCLUDE globals.ink

{ pokemon_name == "": -> main | -> already_chose}

=== main ===
Which pokemon do you choose? #speaker:Random Mage
    + [Charmy]
        -> chosen("Charmy")
    + [Burba]
        -> chosen("Burba")
    + [Gaybian]
        -> chosen("Gaybian")
        
=== chosen(pokemon) ===
~ pokemon_name = pokemon
You chose {pokemon}!
-> END

=== already_chose ===
You already chose {pokemon_name}
-> END