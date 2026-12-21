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
    
    public static weather_machine instance;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }
    
    public WeatherState weather_state = WeatherState.SUNNY;

    private WeatherState last_random_state = WeatherState.SUNNY;
    private ParticleSystem rain;
    
    WeatherState get_random_state()
    {
        int state = (int)last_random_state;
        while (state == (int)last_random_state)
        {
            state = Random.Range(1, 4);
        }

        last_random_state = (WeatherState)state;
        //Debug.Log("state was " + state);
        return (WeatherState)state;
    }
    
    void Start()
    {
        rain = GetComponent<ParticleSystem>();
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
    }
    
    public void next_state()
    {
        //Debug.Log("next state");
        switch (weather_state)
        {
            case WeatherState.MORNING:
                //set to one of the next three
                camera.instance.GetComponent<Camera>().backgroundColor = Color.orange;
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
                //set to night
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
