#include <stdio.h>
#include <ctype.h>
#include <string.h>
#include <stdint.h>
#include <stdlib.h>
#include <uv.h>

void showAllNetworkInterfaces();
void showWifiNetworkInterfaces();

int main(int argc, char **argv) {
    char* command;

    if(argc > 1){
        command = malloc(strlen(argv[1]) + 1);
        for(int i = 0; i < strlen(argv[1]); i++){
            command[i] = (char)tolower((int)argv[1][i]);
        }
        command[strlen(argv[1])] = '\0';
    }

    if(argc > 1 && strcmp(command, "wlan") == 0){
        showWifiNetworkInterfaces();
    }
    else{
        showAllNetworkInterfaces();
    }
    free(command);
    return 0;
}


void showAllNetworkInterfaces(){
    char buf[512];
    uv_interface_address_t* info;
    int count;

    uv_interface_addresses(&info, &count);

    printf("Number of Network Interfaces: %d\n", count);
    for(int i = 0; i < count; i++){
        uv_interface_address_t interface_a = info[i];
        printf("Name: %s\n", interface_a.name);
        printf("Internal: %s\n", interface_a.is_internal ? "Yes" : "No");

        if(interface_a.address.address4.sin_family == AF_INET){
            uv_ip4_name(&interface_a.address.address4, buf, 512);
            printf("Ipv4 address: %s\n", buf);
        }
        else if(interface_a.address.address4.sin_family == AF_INET6){
            uv_ip6_name(&interface_a.address.address6, buf, 512);
            printf("Ipv6 address: %s\n", buf);
        }

        printf("\n");
    }
    uv_free_interface_addresses(info, count);
}

void showWifiNetworkInterfaces(){
    char buf[512];
    uv_interface_address_t* info;
    int count;

    uv_interface_addresses(&info, &count);

    uint8_t interfacesCount = 0;
    uint8_t* interfacesIndex = malloc(count * sizeof(int));

    memset(interfacesIndex, 0, (size_t)(sizeof(uint8_t) * count));

    

    for(size_t i = 0; i < count; i++){
        if(strcmp(info[i].name, "Wi-Fi") == 0){
            interfacesIndex[i] = 1;
            interfacesCount++;
        }
    }

    printf("Number of Wi-Fi interfaces: %d\n", interfacesCount);

    for(int i = 0; i < count; i++){
        if(interfacesIndex[i] == 1){
            printf("Name: %s\n", info[i].name);
            printf("Internal: %s\n", info[i].is_internal ? "Yes" : "No");

            if(info[i].address.address4.sin_family == AF_INET){
                uv_ip4_name(&info[i].address.address4, buf, 512);
                printf("IPV4: %s\n", buf);
            }
            else if(info[i].address.address4.sin_family == AF_INET6){
                uv_ip6_name(&info[i].address.address6, buf, 512);
                printf("IPV6: %s\n", buf);
            }
        }
    }
    uv_free_interface_addresses(info, count);
    free(interfacesIndex);
}