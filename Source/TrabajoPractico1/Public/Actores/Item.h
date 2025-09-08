// Fill out your copyright notice in the Description page of Project Settings.

#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "Item.generated.h"

UCLASS()
class TRABAJOPRACTICO1_API AItem : public AActor
{
	GENERATED_BODY()
	
public:	
	// Sets default values for this actor's properties
	AItem();

	// Called every frame
	virtual void Tick(float DeltaTime) override;

	UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Props")
	int salud;

	UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Props")
	int armadura;

	UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Props")
	int defensa;

	UPROPERTY(EditAnywhere,BlueprintReadWrite)
	void MostrarMensaje();

protected:
	// Called when the game starts or when spawned
	virtual void BeginPlay() override;



};
