using UnityEngine;

public enum WeatherState {MORNING, SUNNY, CLOUDY, RAINY, NIGHT}

public class weather_machine : MonoBehaviour
{
    //set a random weather condition at the start of every level
    //should be a singleton
    //morning - orange background
    
    //sunny - yellow background
    //cloudy - grey background
    //rainy - dark grey background, rain particles
    
    //night - dark blue background, light from player
    
    //rotates between these states, picking a random one from the middle three
    //starts from the middle
    
    //states
    public WeatherState weather_state = WeatherState.SUNNY;
    private WeatherState last_random_state = WeatherState.SUNNY;
    
    private ParticleSystem rain;
    
    //randomise weather
    WeatherState get_random_state()
    {
        //generate a random state out of sunny, cloudy and rainy until different from the last generated
        int state = (int)last_random_state;
        while (state == (int)last_random_state)
        {
            state = Random.Range(1, 4);
        }

        last_random_state = (WeatherState)state;
        return (WeatherState)state;
    }
    
    void Start()
    {
        //get rain particles and set random state
        rain = GetComponent<ParticleSystem>();
        weather_state = get_random_state();
        
        //set weather
        switch (weather_state)
        {
            case WeatherState.SUNNY:
                camera.instance.GetComponent<Camera>().backgroundColor = Color.softYellow;
                break;
            
            case WeatherState.CLOUDY:
                camera.instance.GetComponent<Camera>().backgroundColor = Color.lightGray;
                break;
            
            case WeatherState.RAINY:
                camera.instance.GetComponent<Camera>().backgroundColor = Color.darkGray;
                rain.Play();
                break;
        }
    }
    
    //move to next weather
    public void next_state()
    {
        switch (weather_state)
        {
            case WeatherState.MORNING:
                //set to one of the next three
                weather_state = get_random_state();
                switch (weather_state)
                {
                    case WeatherState.SUNNY:
                        camera.instance.GetComponent<Camera>().backgroundColor = Color.softYellow;
                        break;
                    case WeatherState.CLOUDY:
                        camera.instance.GetComponent<Camera>().backgroundColor = Color.lightGray;
                        break;
                    case WeatherState.RAINY:
                        camera.instance.GetComponent<Camera>().backgroundColor = Color.darkGray;
                        rain.Play();
                        break;
                }
                break;
            
            case WeatherState.SUNNY: case WeatherState.CLOUDY: case WeatherState.RAINY:
                //set to night, stop rain
                weather_state = WeatherState.NIGHT;
                camera.instance.GetComponent<Camera>().backgroundColor = Color.navyBlue;
                rain.Stop();
                break;
            
            case WeatherState.NIGHT:
                //set to morning
                weather_state = WeatherState.MORNING;
                camera.instance.GetComponent<Camera>().backgroundColor = Color.orange;
                break;
        }
    }
}
